using System.IO;
using System.Linq;
using Neverwas.Study;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;

public static class MakePassage
{
    const string Root="Assets/Neverwas/Passage/";
    const string Scene=Root+"Passage.unity";
    const string Model=Root+"Walker.fbx";

    static Material Finish(string name, string hex, float smooth, float metallic=0, string map=null, float glow=0)
    {
        var shader=Shader.Find("Universal Render Pipeline/Lit");
        var path=Root+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m=new Material(shader); AssetDatabase.CreateAsset(m,path); }
        m.shader=shader;
        ColorUtility.TryParseHtmlString("#"+hex,out var c);
        m.SetColor("_BaseColor",c);
        m.SetFloat("_Metallic",metallic);
        m.SetFloat("_Smoothness",smooth);
        if (map!=null)
        {
            string normal=Root+(map=="Face"?"FaceNormal.jpg":map+"_nor_gl_1k.jpg");
            string diff=Root+(map=="Face"?"Face.jpg":map+"_diff_1k.jpg");
            var imp=(TextureImporter)AssetImporter.GetAtPath(normal);
            if (imp.textureType!=TextureImporterType.NormalMap)
            {
                imp.textureType=TextureImporterType.NormalMap;
                imp.SaveAndReimport();
            }
            m.EnableKeyword("_NORMALMAP");
            m.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(normal));
            m.SetFloat("_BumpScale",map=="Face"?.88f:.36f);
            m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(diff));
            if (name=="Damask") m.SetTextureScale("_BaseMap",new Vector2(2,4));
        }
        if (glow>0)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor",c.linear*glow);
            m.globalIlluminationFlags=MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    public static void Prepare()
    {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camera=new GameObject("View",typeof(Camera),typeof(AudioListener));
        camera.tag="MainCamera";
        var study=new GameObject("Passage 03").AddComponent<Passage>();
        study.plateShader=AssetDatabase.LoadAssetAtPath<Shader>(Root+"Plate.shader");
        study.passenger=AssetDatabase.LoadAssetAtPath<GameObject>(Model);
        study.walk=AssetDatabase.LoadAllAssetsAtPath(Model).OfType<AnimationClip>().Single(a=>a.name=="walk");
        study.finishes=new[]{
            Finish("Passenger","FFFFFF",.24f,0,"Face"),
            Finish("Mahogany","FFEAD5",.51f,0,"wood_table_001"),
            Finish("Veneer","916F5B",.42f,0,"rosewood_veneer_02"),
            Finish("Linen","FFF5E8",.17f,0,"white_plaster_02"),
            Finish("Damask","C6CCAB",.12f,0,"quatrefoil_jacquard_fabric"),
            Finish("Brass","D59B58",.68f,.75f),
            Finish("Onyx","151819",.38f,.18f),
            Finish("Enamel","D7CBB1",.42f),
            Finish("Opal","FFDA9B",.22f,0,null,5),
            Finish("Atlantic","163958",.83f,.36f,null,.48f),
            Finish("Gilt","F8CB78",.56f,.55f)
        };
        study.finishes[0].shader=AssetDatabase.LoadAssetAtPath<Shader>(Root+"Worsted.shader");
        EditorUtility.SetDirty(study.finishes[0]);
        var glass=study.finishes[9];
        glass.shader=AssetDatabase.LoadAssetAtPath<Shader>(Root+"Portlight.shader");
        EditorUtility.SetDirty(glass);
        AssetDatabase.SaveAssets();
        if (!EditorSceneManager.SaveScene(scene,Scene)) throw new IOException(Scene);
        EditorSceneManager.OpenScene(Scene);
        Build();
    }

    [MenuItem("Neverwas/Build Passage 03 study")]
    public static void Build()
        => BuildStudy("Passage-03-Sound");

    [MenuItem("Neverwas/Build Passage 04 reception")]
    public static void BuildReception()
        => BuildStudy("Passage-04","NW_RECEPTION");

    [MenuItem("Neverwas/Build Passage 05 crowd comparison")]
    public static void BuildScale()
        => BuildStudy("Passage-05","NW_RECEPTION","NW_SCALE");

    [MenuItem("Neverwas/Build Passage 06 detail menu")]
    public static void BuildMenu()
        => BuildStudy("Passage-06","NW_RECEPTION","NW_SCALE","NW_MENU");

    [MenuItem("Neverwas/Build Passage 07 performance study")]
    public static void BuildPerformance()
        => BuildStudy("Passage-07","NW_RECEPTION","NW_SCALE","NW_MENU","NW_PERFORMANCE");

    [MenuItem("Neverwas/Build Passage 08 efficiency study")]
    public static void BuildEfficiency() => BuildTimed("Passage-08",
        "NW_RECEPTION","NW_SCALE","NW_MENU","NW_PERFORMANCE","NW_EFFICIENCY");

    [MenuItem("Neverwas/Build Passage 09 moving crowd")]
    public static void BuildFlow() => BuildTimed("Passage-09",
        "NW_RECEPTION","NW_SCALE","NW_MENU","NW_PERFORMANCE","NW_EFFICIENCY","NW_FLOW");

    [MenuItem("Neverwas/Build Passage 10 endurance")]
    public static void BuildEndurance() => BuildTimed("Passage-10",
        "NW_RECEPTION","NW_SCALE","NW_MENU","NW_PERFORMANCE","NW_EFFICIENCY","NW_FLOW","NW_ENDURANCE");

    [MenuItem("Neverwas/Build Passage 11 gallery")]
    public static void BuildGallery() => BuildGalleryPlayer("Passage-11");

    [MenuItem("Neverwas/Build Passage 11 automatic battery test")]
    public static void BuildGalleryAuto() => BuildGalleryPlayer("Passage-11-Auto");

    [MenuItem("Neverwas/Build Passage 12 finish")]
    public static void BuildFinish() => BuildTimed("Passage-12",
        "NW_RECEPTION","NW_SCALE","NW_MENU","NW_PERFORMANCE","NW_EFFICIENCY","NW_FLOW","NW_ENDURANCE","NW_GALLERY","NW_FINISH");

    [MenuItem("Neverwas/Build Evacuation 01")]
    public static void BuildEvacuation() => BuildTimed("Evacuation-01",
        "NW_RECEPTION","NW_SCALE","NW_MENU","NW_PERFORMANCE","NW_EFFICIENCY","NW_FLOW","NW_ENDURANCE","NW_GALLERY","NW_FINISH","NW_EVACUATION");

    static void BuildGalleryPlayer(string folder) => BuildTimed(folder,
        "NW_RECEPTION","NW_SCALE","NW_MENU","NW_PERFORMANCE","NW_EFFICIENCY","NW_FLOW","NW_ENDURANCE","NW_GALLERY");

    static void BuildTimed(string folder, params string[] defines)
    {
        bool timing=PlayerSettings.enableFrameTimingStats;
        try
        {
            PlayerSettings.enableFrameTimingStats=true;
            BuildStudy(folder,defines);
        }
        finally { PlayerSettings.enableFrameTimingStats=timing; }
    }

    static void BuildStudy(string folder, params string[] defines)
    {
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{Scene}, target=BuildTarget.StandaloneWindows64,
            extraScriptingDefines=defines,
            locationPathName=Path.GetFullPath("../Builds/"+folder+"/Passage.exe")
        });
        if (report.summary.result!=BuildResult.Succeeded) throw new IOException(report.summary.result.ToString());
    }
}
