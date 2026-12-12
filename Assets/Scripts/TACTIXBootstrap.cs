using UnityEngine;

public static class TACTIXBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateGame()
    {
        if (Object.FindObjectOfType<TACTIXGame>() != null) return;
        var root = new GameObject("TACTIX Runtime");
        root.AddComponent<TACTIXGame>();
    }
}

public sealed class TACTIXGame : MonoBehaviour
{
    private int score;
    private int remaining;
    private bool started;
    private bool paused = true;
    private GUIStyle titleStyle, hudStyle, hintStyle, buttonStyle;
    private Material groundMat, obstacleMat, treeMat, trunkMat, droneMat, glowMat;

    private void Awake()
    {
        Application.targetFrameRate = 120;
        BuildMaterials();
        BuildWorld();
        BuildPlayer();
        BuildTargets();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void BuildMaterials()
    {
        groundMat = MakeMaterial(new Color(.25f,.32f,.25f));
        obstacleMat = MakeMaterial(new Color(.36f,.42f,.42f));
        treeMat = MakeMaterial(new Color(.10f,.25f,.16f));
        trunkMat = MakeMaterial(new Color(.28f,.20f,.13f));
        droneMat = MakeMaterial(new Color(.95f,.56f,.18f), new Color(.3f,.11f,.02f));
        glowMat = MakeMaterial(new Color(.25f,.82f,.9f), new Color(.05f,.3f,.38f));
    }

    private Material MakeMaterial(Color color, Color emission = default)
    {
        var shader = Shader.Find("Standard");
        var mat = new Material(shader);
        mat.color = color;
        if (emission.maxColorComponent > 0f)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission);
        }
        return mat;
    }

    private void BuildWorld()
    {
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.55f,.64f,.67f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = .006f;
        RenderSettings.ambientLight = new Color(.48f,.55f,.58f);
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.25f;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        sun.shadows = LightShadows.Soft;

        MakeCube("Training ground", new Vector3(0,-.5f,0), new Vector3(220,1,220), groundMat);
        for (int i=0;i<34;i++)
        {
            float x=Random.Range(-48f,48f), z=Random.Range(-48f,48f);
            if (new Vector2(x,z).magnitude < 12f) continue;
            float h=Random.Range(2.5f,7f);
            MakeCube("Concrete obstacle",new Vector3(x,h*.5f,z),
                new Vector3(Random.Range(2f,4.5f),h,Random.Range(2f,4.5f)),obstacleMat);
        }
        for (int i=0;i<52;i++)
        {
            float x=Random.Range(-55f,55f), z=Random.Range(-55f,55f);
            if (new Vector2(x,z).magnitude < 13f) continue;
            MakeTree(new Vector3(x,0,z));
        }
        for (int i=0;i<8;i++)
            MakeCube("Range barrier",new Vector3((i-3.5f)*5f,.55f,-13f),new Vector3(3,1.1f,1.2f),obstacleMat);
    }

    private void MakeCube(string name, Vector3 position, Vector3 scale, Material material)
    {
        var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name=name; obj.transform.position=position; obj.transform.localScale=scale;
        obj.GetComponent<Renderer>().sharedMaterial=material;
    }

    private void MakeTree(Vector3 p)
    {
        var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name="Tree trunk"; trunk.transform.position=p+Vector3.up*.8f;
        trunk.transform.localScale=new Vector3(.22f,.8f,.22f);
        trunk.GetComponent<Renderer>().sharedMaterial=trunkMat;
        var crown=GameObject.CreatePrimitive(PrimitiveType.Capsule);
        crown.name="Tree crown"; crown.transform.position=p+Vector3.up*2.7f;
        crown.transform.localScale=new Vector3(1.7f,1.6f,1.7f);
        crown.GetComponent<Renderer>().sharedMaterial=treeMat;
        Object.Destroy(crown.GetComponent<Collider>());
    }

    private void BuildPlayer()
    {
        var player=new GameObject("Player");
        player.transform.position=new Vector3(0,.1f,8);
        var controller=player.AddComponent<CharacterController>();
        controller.height=1.8f; controller.radius=.38f; controller.center=Vector3.up*.9f;
        var cameraObject=new GameObject("First Person Camera");
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition=Vector3.up*1.62f;
        var cam=cameraObject.AddComponent<Camera>();
        cam.fieldOfView=76f; cam.nearClipPlane=.05f;
        cameraObject.AddComponent<AudioListener>();
        player.AddComponent<TACTIXPlayer>().SetCamera(cameraObject.transform,cam);
    }

    private void BuildTargets()
    {
        for(int i=0;i<7;i++)
        {
            var target=new GameObject("Training drone "+(i+1));
            target.transform.position=new Vector3(Random.Range(-13f,13f),Random.Range(2.5f,5.5f),Random.Range(-42f,-15f));
            var body=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            body.name="Drone core"; body.transform.SetParent(target.transform,false);
            body.transform.localScale=Vector3.one*.85f;
            body.GetComponent<Renderer>().sharedMaterial=droneMat;
            var ring=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name="Energy ring"; ring.transform.SetParent(target.transform,false);
            ring.transform.localPosition=Vector3.zero; ring.transform.localRotation=Quaternion.Euler(90,0,0);
            ring.transform.localScale=new Vector3(1.25f,.045f,1.25f);
            ring.GetComponent<Renderer>().sharedMaterial=glowMat;
            Object.Destroy(ring.GetComponent<Collider>());
            var col=target.AddComponent<SphereCollider>(); col.radius=.72f;
            target.AddComponent<TACTIXDrone>();
        }
        remaining=7;
    }

    public void TargetHit(TACTIXDrone target)
    {
        if(target==null)return;
        score+=100; remaining--;
        Destroy(target.gameObject);
    }

    private void OnGUI()
    {
        if(titleStyle==null)
        {
            titleStyle=new GUIStyle(GUI.skin.label){fontSize=30,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
            hudStyle=new GUIStyle(GUI.skin.label){fontSize=18,fontStyle=FontStyle.Bold};
            hintStyle=new GUIStyle(GUI.skin.label){fontSize=13,normal={textColor=new Color(.8f,.86f,.88f)}};
            buttonStyle=new GUIStyle(GUI.skin.button){fontSize=17,fontStyle=FontStyle.Bold};
        }
        GUI.Label(new Rect(24,18,520,34),"TACTIX  /  TRAINING                                      SECTOR 07",hudStyle);
        GUI.Label(new Rect(24,55,520,28),remaining>0?"Найди учебные дроны":"Полигон очищен — тренировка завершена",hintStyle);
        GUI.Label(new Rect(24,Screen.height-66,500,30),"ЗДОРОВЬЕ  100       СЧЁТ  "+score.ToString("0000"),hudStyle);
        GUI.Label(new Rect(24,Screen.height-34,900,24),"WASD — движение  |  Мышь — обзор  |  Space — прыжок  |  Shift — бег  |  ЛКМ — импульс",hintStyle);
        if(paused)
        {
            GUI.Box(new Rect(Screen.width/2-230,Screen.height/2-145,460,290),"");
            GUI.Label(new Rect(Screen.width/2-210,Screen.height/2-125,420,58),"TACTIX",titleStyle);
            GUI.Label(new Rect(Screen.width/2-210,Screen.height/2-60,420,32),"ТРЕНИРОВОЧНЫЙ ПОЛИГОН",hudStyle);
            GUI.Label(new Rect(Screen.width/2-195,Screen.height/2-20,390,48),"Исследуй локацию и порази летающие тренировочные дроны.",hintStyle);
            if(GUI.Button(new Rect(Screen.width/2-95,Screen.height/2+55,190,48),started?"ПРОДОЛЖИТЬ":"НАЧАТЬ",buttonStyle))
            {
                started=true; paused=false; Cursor.lockState=CursorLockMode.Locked; Cursor.visible=false;
            }
        }
        if(!paused && GUI.Button(new Rect(Screen.width-125,18,100,32),"МЕНЮ"))
        {
            paused=true; Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
        }
    }

    public void PauseFromPlayer()
    {
        paused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public bool IsPlaying => started && !paused;
}
