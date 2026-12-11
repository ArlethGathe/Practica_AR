using System;
using System.Linq;
using UnityEngine;
using UnityEditor;

public static partial class DepartmentBuilder
{
    private static void Garage()
    {
        parent = Group("07 Cochera");
        Box("Losa de cochera",12.06f,-.092f,3.17f,3.70f,.18f,6.36f,concrete);
        Box("Acceso vehicular",12.06f,-.139f,-1.61f,3.71f,.14f,3.22f,concrete);
        Box("Tope de estacionamiento",12.07f,.069f,5.68f,1.92f,.15f,.22f,rubber);
        foreach (float x in new[] {11.24f,12.9f})
            Box("Reflectante de tope",x,.149f,5.68f,.22f,.012f,.19f,amber);
        Box("Murete de cochera",13.97f,.215f,3.29f,.19f,.44f,6.12f,exterior);
        Lamp("Foco exterior cochera",10.23f,2.48f,2.6f,7.0f,6.2f);
        Beetle();
    }

    private static void Rooftop()
    {
        parent = Group("08 Azotea");
        var top = parent;
        Box("Losa plana de concreto",5,2.92f,4,10.25f,.24f,8.25f,concrete);
        Box("Cielo raso pintado",5,2.795f,4,10.02f,.027f,8.02f,paint);
        Box("Impermeabilizante terracota",5,3.047f,4,10.22f,.016f,8.22f,roof);
        foreach (float z in new[] {-.035f,8.035f})
        {
            Box("Pretil fachada y fondo",5,3.31f,z,10.24f,.52f,.18f,exterior);
            Box("Remate de concreto",5,3.588f,z,10.26f,.058f,.25f,concrete);
        }
        foreach (float x in new[] {-.035f,10.035f})
        {
            Box("Pretil lateral",x,3.31f,4,.18f,.52f,8f,exterior);
            Box("Remate lateral",x,3.588f,4,.25f,.058f,8f,concrete);
        }
        Box("Registro de acceso a azotea",2.05f,3.155f,2.6f,.99f,.2f,1.16f,concrete);
        Box("Tapa metálica del registro",2.05f,3.277f,2.6f,1.04f,.045f,1.21f,steel);
        Rod("Asa de registro",new Vector3(1.85f,3.32f,2.25f),new Vector3(2.20f,3.32f,2.25f),.031f,trim);
        Lamp("Foco exterior azotea",8.67f,4.14f,4.55f,5.1f,5.9f);
        Rod("Poste de luminaria",new Vector3(8.67f,3.054f,4.55f),new Vector3(8.67f,4.16f,4.55f),.063f,trim);
        Rod("Coladera pluvial",new Vector3(8.96f,3.047f,7.4f),new Vector3(8.96f,3.069f,7.4f),.18f,steel);

        parent = Part("Tinaco tipo Rotoplas 1100 L",3.60f,3.05f,5.36f);
        const float tx=3.60f, tz=5.36f, ty=3.39f;
        Box("Dado de concreto de soporte",tx,3.115f,tz,1.53f,.13f,1.53f,concrete);
        foreach (float dx in new[] {-.46f,.46f})
        foreach (float dz in new[] {-.46f,.46f})
            Box("Pata de soporte",tx+dx,3.238f,tz+dz,.113f,.2f,.113f,steel);
        Box("Plataforma del tinaco",tx,3.367f,tz,1.43f,.052f,1.43f,steel);
        WaterTankShell(tx,ty,tz);
        Profile("Tapa superior circular roscada","TapaTinaco",tx,ty+1.14f,tz,pe,
            (0,0),(0,.208f),(.014f,.235f),(.069f,.235f),(.097f,.205f),(.100f,0));
        foreach (int i in Enumerable.Range(0,12))
        {
            float a=i*Mathf.PI/6;
            Box("Agarre exterior de tapa",tx+Mathf.Sin(a)*.229f,ty+1.188f,tz+Mathf.Cos(a)*.229f,
                .023f,.054f,.025f,pe).transform.rotation=Quaternion.Euler(0,i*30,0);
        }
        Box("Asa de tapa",tx,ty+1.25f,tz,.182f,.046f,.054f,pe);
        Rod("Salida de agua",new Vector3(tx,ty+.16f,tz-.57f),new Vector3(tx,ty+.16f,tz-.88f),.057f,copper);
        Rod("Bajada de agua",new Vector3(tx,ty+.16f,tz-.88f),new Vector3(tx,3.056f,tz-.88f),.046f,copper);
        Valve(tx,ty+.18f,tz-.77f,trim,.09f);
        parent.localScale = new Vector3(.89f,1.12f,.89f);

        parent = top;
        parent = Part("Tanque estacionario 300 L",6.52f,3.05f,5.20f);
        const float gx=6.52f, gz=5.20f, gy=3.425f;
        var tank=Profile("Depósito horizontal con casquetes","Gas300",gx,gy,gz,whiteSteel,
            (-.855f,0),(-.828f,.132f),(-.777f,.234f),(-.702f,.292f),(-.609f,.310f),
            (-.584f,.311f),(.584f,.311f),(.609f,.310f),(.702f,.292f),
            (.777f,.234f),(.828f,.132f),(.855f,0));
        tank.transform.rotation=Quaternion.Euler(0,0,-90);
        foreach (float offset in new[] {-.49f,.49f})
        {
            var seam=Profile("Cordón entre casquete y cuerpo","Soldadura300",gx+offset*1.24f,gy,gz,whiteSteel,
                (-.023f,.31f),(-.010f,.315f),(.010f,.315f),(.023f,.31f));
            seam.transform.rotation=tank.transform.rotation;
            Box("Cuna metálica",gx+offset,3.163f,gz,.151f,.15f,.528f,whiteSteel);
            foreach (float dz in new[] {-.20f,.20f})
            {
                Box("Pata del estacionario",gx+offset,3.112f,gz+dz,.126f,.103f,.105f,whiteSteel);
                Box("Placa de anclaje",gx+offset,3.066f,gz+dz,.206f,.023f,.175f,steel);
            }
        }
        foreach (float dx in new[] {-.25f,.0f,.23f})
            Valve(gx+dx,3.722f,gz,dx==0 ? red : trim,.088f);
        Ellipsoid("Regulador de presión",gx+.28f,3.825f,gz-.12f,.166f,.088f,.135f,steel);
        Rod("Conexión del regulador",new Vector3(gx+.23f,3.828f,gz),
            new Vector3(gx+.28f,3.828f,gz-.16f),.029f,brass);
        Rod("Tubería exterior de gas",new Vector3(gx+.28f,3.825f,gz-.16f),
            new Vector3(gx+.28f,3.08f,gz-.72f),.023f,copper);
        Rod("Tubo horizontal sobre azotea",new Vector3(gx+.28f,3.08f,gz-.72f),
            new Vector3(8.16f,3.08f,gz-.72f),.023f,copper);
        parent.localScale = new Vector3(.654f,1,.965f);

        parent = top;
        GasCylinder();
    }

    private static GameObject WaterTankShell(float x,float y,float z) =>
        Profile("Cuerpo cilíndrico de polietileno","Tinaco1100Liso",x,y,z,pe,
            (0,0),(0,.49f),(.016f,.55f),(.043f,.583f),(.080f,.595f),
            (.17f,.597f),(.18f,.604f),(.207f,.604f),(.218f,.598f),
            (.49f,.599f),(.76f,.598f),(.775f,.605f),(.80f,.605f),(.815f,.598f),
            (.91f,.596f),(.97f,.590f),(1.022f,.568f),(1.065f,.526f),
            (1.104f,.455f),(1.135f,.365f),(1.153f,.275f),(1.158f,.220f),(1.158f,0));

    private static void GasCylinder()
    {
        parent = Part("Cilindro convencional LP 20 kg",5.12f,3.05f,3.46f);
        Vector3 center = parent.position;
        float x=center.x,y=center.y,z=center.z;
        Material gray = Mat("Acero pintado gris LP","818789",.36f,.18f,"esmalte");
        Profile("Anillo inferior de apoyo","Base20Anular",x,y,z,gray,
            (0,.153f),(0,.170f),(.016f,.176f),(.071f,.176f),(.085f,.169f),
            (.085f,.156f),(.012f,.156f),(0,.153f));
        Profile("Cuerpo doméstico con hombros redondeados","Gas20Domestico",x,y,z,gray,
            (.045f,0),(.047f,.074f),(.060f,.121f),(.082f,.156f),(.109f,.178f),
            (.144f,.189f),(.178f,.192f),(.591f,.192f),(.627f,.188f),
            (.659f,.172f),(.687f,.146f),(.710f,.111f),(.725f,.072f),(.729f,.035f),(.729f,0));
        Profile("Soldadura circunferencial discreta","Gas20JuntaDiscreta",x,y,z,gray,
            (.369f,.192f),(.373f,.194f),(.378f,.194f),(.382f,.192f));
        Valve(x,y+.719f,z,trim,.058f);
        Rod("Salida lateral de latón",center+new Vector3(0,.770f,0),
            center+new Vector3(0,.770f,-.065f),.026f,brass);
        Profile("Borde enrollado de collarín","CollarinSuperior20",x,y,z,gray,
            (.844f,.117f),(.846f,.134f),(.854f,.139f),(.867f,.137f),
            (.875f,.129f),(.876f,.119f),(.866f,.115f),(.844f,.117f));
        Profile("Anillo inferior de collarín","CollarinInferior20",x,y,z,gray,
            (.721f,.111f),(.721f,.124f),(.758f,.130f),(.760f,.117f),(.721f,.111f));
        for (int i=0;i<3;i++)
        {
            float start=i*Mathf.PI*2/3 + .16f;
            GridMesh("Puente de collarín y abertura de agarre","Collarin20Puente"+i, gray, 14, 10,
                (u,v) =>
                {
                    float angle=start+u*.74f;
                    float radius=Mathf.Lerp(.124f,.134f,v);
                    return center+new Vector3(Mathf.Sin(angle)*radius,Mathf.Lerp(.746f,.858f,v),Mathf.Cos(angle)*radius);
                }, false);
            GridMesh("Cara interna del collarín","Collarin20PuenteInterior"+i, gray,14,10,
                (u,v) =>
                {
                    float angle=start+u*.74f;
                    float radius=Mathf.Lerp(.112f,.124f,v);
                    return center+new Vector3(Mathf.Sin(angle)*radius,Mathf.Lerp(.746f,.858f,v),Mathf.Cos(angle)*radius);
                }, true);
        }
    }

    private static void Valve(float x,float y,float z,Material handle,float diameter)
    {
        Rod("Cuerpo de válvula de latón",new Vector3(x,y,z),new Vector3(x,y+.077f,z),.047f,brass);
        Rod("Vástago",new Vector3(x,y+.069f,z),new Vector3(x,y+.105f,z),.024f,steel);
        Rod("Volante de válvula",new Vector3(x,y+.096f,z),new Vector3(x,y+.118f,z),diameter,handle);
    }

    private static void Validate()
    {
        foreach (string name in new[] {"01 Arquitectura","02 Sala y comedor","03 Cocina","04 Recámara 1",
            "05 Recámara 2","06 Baño","07 Cochera","08 Azotea","Mesa de encino","Copa de cristal",
            "Garrafón de agua","Taza de café","Plato de porcelana","Botella de vino verde","Pantalla de TV",
            "Espejo de vidrio plateado","Colchón forrado","Volkswagen New Beetle rosa","Losa plana de concreto",
            "Impermeabilizante terracota","Tinaco tipo Rotoplas 1100 L","Tanque estacionario 300 L",
            "Cilindro convencional LP 20 kg"})
            if (GameObject.Find(name)==null) throw new InvalidOperationException("Falta: "+name);

        foreach (string suffix in new[] {"sala y comedor","cocina","recámara 1","recámara 2","baño","exterior cochera","exterior azotea"})
        {
            string name="Foco "+suffix;
            var light = GameObject.Find(name)?.GetComponent<Light>();
            if (light==null || !light.isActiveAndEnabled || light.intensity<=0)
                throw new InvalidOperationException("Falta luz activa: "+name);
        }

        var transforms=UnityEngine.Object.FindObjectsByType<Transform>();
        if (transforms.Count(t=>t.name.StartsWith("Silla ",StringComparison.Ordinal))!=4)
            throw new InvalidOperationException("El comedor debe tener cuatro sillas.");
        foreach (var renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>())
            if (renderer.sharedMaterials.Any(m=>m==null || !m.shader.isSupported ||
                !AssetDatabase.GetAssetPath(m).StartsWith(Art+"/Materials/",StringComparison.Ordinal)))
                throw new InvalidOperationException("Material inválido en "+renderer.name);

        CheckMaterial("Losa plana de concreto",concrete,true);
        CheckMaterial("Impermeabilizante terracota",roof,true);
        CheckMaterial("Cuerpo cilíndrico de polietileno",pe,true);
        CheckMaterial("Depósito horizontal con casquetes",whiteSteel,true);
        CheckMaterial("Cuerpo doméstico con hombros redondeados",Materials["Acero pintado gris LP"],true);
        CheckMaterial("Losa de cochera",concrete,true);
        CheckMaterial("Fachada izquierda",exterior,true);
        CheckMaterial("Pasillo tramo 1",paint,true);
        CheckMaterial("Piso sala y comedor",tile,true);
        CheckMaterial("Piso baño",bathTile,true);
        CheckMaterial("Cubierta veta longitudinal",wood,true);
        CheckMaterial("Asiento tallado",wood,true);
        CheckMaterial("Copa de cristal",glass,false);
        CheckMaterial("Botella de vino verde",wine,false);
        CheckMaterial("Plato de porcelana",porcelain,true);
        CheckMaterial("Taza de café",porcelain,true);
        CheckMaterial("Garrafón de agua",pet,true);
        CheckMaterial("Espejo de vidrio plateado",chrome,false);
        CheckMaterial("Colchón forrado",linen,true);
        CheckMaterial("Colcha tejida",quilt,true);
        CheckMaterial("Marco de TV en muro",black,true);
        CheckMaterial("Pantalla de TV",screen,false);
        var vehicle=GameObject.Find("Volkswagen New Beetle rosa");
        if (PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(vehicle)!=NewBeetleImport.PrefabPath)
            throw new InvalidOperationException("El vehículo debe proceder del prefab FBX.");
    }

    private static void CheckMaterial(string name,Material expected,bool mapped)
    {
        var renderer=GameObject.Find(name)?.GetComponent<MeshRenderer>();
        if (renderer==null || renderer.sharedMaterial!=expected ||
            (mapped && (expected.GetTexture("_BaseMap")==null || expected.GetTexture("_BumpMap")==null)))
            throw new InvalidOperationException("Acabado incorrecto en "+name);
    }

    private static string Report() =>
        $"Departamento guardado y validado. {Materials.Count} materiales, {Views.Count} cámaras, " +
        $"{UnityEngine.Object.FindObjectsByType<Light>().Length} luces y " +
        $"{UnityEngine.Object.FindObjectsByType<MeshRenderer>().Length} renderizadores.";
}



