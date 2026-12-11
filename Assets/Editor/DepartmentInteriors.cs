using UnityEngine;
using UnityEngine.Rendering;

public static partial class DepartmentBuilder
{
    private static void Architecture()
    {
        Box("Cimentación",5,-.14f,4,10.24f,.25f,8.24f,concrete);
        Floor("Piso sala y comedor",2.65f,1.65f,5.3f,3.3f,tile);
        Floor("Piso cocina",7.65f,1.65f,4.7f,3.3f,tile);
        Floor("Piso pasillo",5,3.65f,10,.7f,tile);
        Floor("Piso recámara 1",1.9f,6,3.8f,4,tile);
        Floor("Piso recámara 2",5.65f,6,3.7f,4,tile);
        Floor("Piso baño",8.75f,6,2.5f,4,bathTile);

        WallX("Fachada izquierda",0,1.68f,0,exterior);
        WallX("Dintel entrada",1.68f,2.72f,0,exterior,2.12f,2.8f);
        WallX("Machón de fachada",2.72f,3.02f,0,exterior);
        Window("Ventana comedor",3.02f,4.9f,0,1,2.2f,exterior);
        WallX("Machón central",4.9f,6.57f,0,exterior);
        Window("Ventana cocina",6.57f,8.65f,0,1.15f,2.22f,exterior);
        WallX("Fachada derecha",8.65f,10,0,exterior);
        WallZ("Lateral poniente",0,0,8,exterior);
        WallZ("Lateral oriente",10,0,8,exterior);

        WallX("Muro posterior izquierdo",0,.65f,8,exterior);
        Window("Ventana recámara 1",.65f,2.96f,8,.95f,2.25f,exterior);
        WallX("Muro posterior medio",2.96f,4.48f,8,exterior);
        Window("Ventana recámara 2",4.48f,6.78f,8,.95f,2.25f,exterior);
        WallX("Muro posterior derecho",6.78f,8.18f,8,exterior);
        Window("Ventana alta baño",8.18f,9.42f,8,1.68f,2.26f,exterior);
        WallX("Cierre posterior",9.42f,10,8,exterior);

        WallZ("División recámaras",3.8f,4,8,paint);
        WallZ("División baño",7.5f,4,8,paint);
        WallZ("División sala cocina",5.3f,0,3.21f,paint);
        WallX("Pasillo tramo 1",0,2.6f,4,paint);
        WallX("Dintel recámara 1",2.6f,3.55f,4,paint,2.1f,2.8f);
        WallX("Pasillo tramo 2",3.55f,4.1f,4,paint);
        WallX("Dintel recámara 2",4.1f,5.03f,4,paint,2.1f,2.8f);
        WallX("Pasillo tramo 3",5.03f,7.75f,4,paint);
        WallX("Dintel baño",7.75f,8.66f,4,paint,2.1f,2.8f);
        WallX("Pasillo tramo 4",8.66f,10,4,paint);
        DoorFrame("Acceso principal",1.68f,2.72f,0);
        DoorFrame("Acceso recámara 1",2.6f,3.55f,4);
        DoorFrame("Acceso recámara 2",4.1f,5.03f,4);
        DoorFrame("Acceso baño",7.75f,8.66f,4);
    }

    private static void Floor(string name,float x,float z,float w,float d,Material m) =>
        Box(name,x,-.038f,z,w,.075f,d,m);
    private static void WallX(string name,float a,float b,float z,Material m,float low=0,float high=2.8f) =>
        Box(name,(a+b)/2,(low+high)/2,z,b-a,high-low,.16f,m);
    private static void WallZ(string name,float x,float a,float b,Material m) =>
        Box(name,x,1.4f,(a+b)/2,.16f,2.8f,b-a,m);

    private static void Window(string name,float a,float b,float z,float low,float high,Material wall)
    {
        float x = (a+b)/2, y = (low+high)/2;
        WallX(name+" antepecho",a,b,z,wall,0,low);
        WallX(name+" dintel",a,b,z,wall,high,2.8f);
        Box(name+" cristal",x,y,z,b-a-.09f,high-low-.07f,.017f,glass);
        foreach (float edge in new[] {a+.027f,x,b-.027f})
            Box(name+" perfil vertical",edge,y,z,.05f,high-low,.084f,trim);
        foreach (float edge in new[] {low+.024f,high-.024f})
            Box(name+" perfil horizontal",x,edge,z,b-a,.048f,.09f,trim);
        Box(name+" alféizar",x,low-.023f,z,b-a+.1f,.045f,.24f,porcelain);
    }

    private static void DoorFrame(string name,float a,float b,float z)
    {
        foreach (float x in new[] {a+.024f,b-.024f})
            Box(name+" jamba",x,1.06f,z,.048f,2.12f,.195f,wood);
        Box(name+" marco superior",(a+b)/2,2.10f,z,b-a,.05f,.195f,wood);
    }

    private static void Dining()
    {
        parent = Group("02 Sala y comedor");
        var room = parent;
        parent = Part("Mesa de encino",3.68f,0,1.91f);
        Box("Cubierta veta longitudinal",3.68f,.756f,1.91f,1.62f,.068f,.88f,wood);
        Box("Faldón de mesa",3.68f,.685f,1.91f,1.47f,.11f,.72f,wood);
        foreach (float x in new[] {3.0f,4.36f})
        foreach (float z in new[] {1.59f,2.23f})
            Box("Pata de encino",x,.35f,z,.072f,.7f,.072f,wood);

        parent = room;
        for (int i=0;i<4;i++)
        {
            float x = i%2==0 ? 3.29f : 4.07f;
            float z = i<2 ? 1.17f : 2.65f;
            float sign = i<2 ? -1 : 1;
            parent = Part("Silla "+(i+1)+" de encino",x,0,z);
            Box("Asiento tallado",x,.445f,z,.44f,.058f,.43f,wood);
            foreach (float dx in new[] {-.175f,.175f})
            foreach (float dz in new[] {-.17f,.17f})
                Rod("Pata torneada",new Vector3(x+dx*1.13f,.01f,z+dz*1.13f),
                    new Vector3(x+dx,.463f,z+dz),.045f,wood);
            foreach (float dx in new[] {-.177f,.177f})
                Box("Montante de respaldo",x+dx,.665f,z+.18f*sign,.044f,.46f,.05f,wood);
            foreach (float y in new[] {.675f,.823f})
                Box("Travesaño del respaldo",x,y,z+.18f*sign,.39f,.071f,.039f,wood);
            parent = room;
        }

        foreach (float x in new[] {3.28f,4.06f})
        {
            Profile("Plato de porcelana","Plato",x,.791f,1.76f,porcelain,
                (0,0),(0,.077f),(.008f,.10f),(.017f,.117f),(.024f,.119f),(.028f,.116f),
                (.023f,.108f),(.012f,.078f),(.011f,0));
            Profile("Copa de cristal","Copa",x,.791f,2.13f,glass,
                (0,0),(0,.032f),(.006f,.034f),(.010f,.012f),(.014f,.004f),(.089f,.004f),
                (.101f,.012f),(.119f,.035f),(.146f,.043f),(.173f,.041f),(.197f,.035f),
                (.197f,.033f),(.170f,.039f),(.145f,.040f),(.121f,.031f),(.106f,.011f),(.106f,0));
            Mug(x+.20f,.791f,1.78f);
        }
        Profile("Botella de vino verde","Botella",3.68f,.791f,2.05f,wine,
            (0,0),(0,.035f),(.012f,.039f),(.209f,.039f),(.226f,.034f),(.248f,.013f),
            (.305f,.013f),(.309f,.016f),(.321f,.016f),(.322f,0));
        Rod("Cápsula de cuello",new Vector3(3.68f,1.076f,2.05f),new Vector3(3.68f,1.115f,2.05f),.033f,red);

        Box("Marco de TV en muro",5.18f,1.68f,1.67f,.079f,.72f,1.31f,black);
        Box("Pantalla de TV",5.135f,1.69f,1.67f,.024f,.657f,1.25f,screen);
        Ellipsoid("Indicador de espera",5.119f,1.343f,1.12f,.012f,.013f,.013f,red);
        Box("Banco tapizado",.53f,.25f,2.28f,.63f,.48f,1.45f,wood);
        Box("Cojín del banco",.53f,.52f,2.28f,.61f,.12f,1.43f,quilt);
        Lamp("Foco sala y comedor",3.21f,2.66f,1.42f,5.5f,4.5f);
        Lamp("Foco acceso y pasillo",5.34f,2.66f,3.52f,2.3f,3.4f);
    }

    private static void Mug(float x,float y,float z)
    {
        Profile("Taza de café","Taza",x,y,z,porcelain,
            (0,0),(0,.036f),(.013f,.042f),(.092f,.046f),(.099f,.045f),
            (.099f,.04f),(.09f,.039f),(.022f,.035f),(.019f,0));
        Loop("Asa de taza",new Vector3(x+.048f,y+.057f,z),.028f,.025f,.005f,porcelain);
    }

    private static void Loop(string name,Vector3 center,float rx,float ry,float thickness,Material material)
    {
        for (int i=0;i<16;i++)
        {
            float a=i*Mathf.PI/8, b=(i+1)*Mathf.PI/8;
            Rod(name,center+new Vector3(Mathf.Cos(a)*rx,Mathf.Sin(a)*ry,0),
                     center+new Vector3(Mathf.Cos(b)*rx,Mathf.Sin(b)*ry,0),thickness*2,material);
        }
    }

    private static void Kitchen()
    {
        parent = Group("03 Cocina");
        for (int i=0;i<4;i++)
        {
            float z=.66f+i*.65f;
            Box("Módulo bajo de cocina",9.55f,.45f,z,.73f,.9f,.643f,sage);
            Box("Puerta laqueada",9.17f,.47f,z,.035f,.75f,.61f,sage);
            Rod("Tirador",new Vector3(9.126f,.74f,z-.11f),new Vector3(9.126f,.74f,z+.11f),.022f,brass);
        }
        Box("Cubierta mineral",9.54f,.917f,1.64f,.79f,.062f,2.64f,porcelain);
        Box("Salpicadero cerámico",9.904f,1.18f,1.64f,.036f,.47f,2.65f,bathTile);
        Box("Tarja de acero",9.49f,.956f,1.11f,.52f,.025f,.64f,steel);
        Box("Interior de tarja",9.49f,.974f,1.11f,.416f,.018f,.51f,trim);
        Box("Desagüe",9.52f,.987f,1.16f,.065f,.008f,.065f,chrome);
        Rod("Grifo base",new Vector3(9.78f,.95f,1.1f),new Vector3(9.78f,1.27f,1.1f),.035f,chrome);
        Rod("Grifo caño",new Vector3(9.78f,1.27f,1.1f),new Vector3(9.57f,1.27f,1.1f),.03f,chrome);
        Box("Parrilla",9.47f,.96f,2.47f,.58f,.034f,.62f,black);
        foreach (float z in new[] {2.32f,2.60f})
        foreach (float x in new[] {9.34f,9.60f})
            Rod("Quemador",new Vector3(x,.978f,z),new Vector3(x,1.005f,z),.145f,steel);
        Box("Refrigerador esmaltado",6.0f,.86f,1f,.71f,1.72f,.72f,whiteSteel);
        Box("Puerta inferior",6.38f,.58f,1f,.06f,1.12f,.69f,whiteSteel);
        Box("Puerta superior",6.38f,1.45f,1f,.06f,.49f,.69f,whiteSteel);
        Rod("Manija refrigerador",new Vector3(6.44f,.78f,.74f),new Vector3(6.44f,1.06f,.74f),.026f,trim);

        Box("Dispensador de garrafón",7.48f,.416f,.43f,.36f,.83f,.36f,whiteSteel);
        Box("Hueco de dispensador",7.48f,.58f,.631f,.24f,.24f,.025f,trim);
        Rod("Grifo dispensador",new Vector3(7.48f,.65f,.63f),new Vector3(7.48f,.65f,.70f),.035f,pet);
        Profile("Garrafón de agua","Garrafon",7.48f,.832f,.43f,pet,
            (0,0),(0,.075f),(.047f,.075f),(.100f,.134f),(.126f,.145f),(.164f,.145f),
            (.172f,.151f),(.188f,.151f),(.196f,.145f),(.262f,.145f),(.269f,.151f),(.286f,.151f),
            (.292f,.145f),(.382f,.145f),(.416f,.129f),(.443f,.09f),(.463f,0));
        Lamp("Foco cocina",8.28f,2.66f,1.71f,5.5f);
    }

    private static void Bedroom(bool main)
    {
        parent = Group(main ? "04 Recámara 1" : "05 Recámara 2");
        float x = main ? 1.13f : 6.06f;
        float w = main ? 1.48f : 1.11f;
        Box("Estructura de cama",x,.235f,6.62f,w+.075f,.29f,2.09f,wood);
        Box("Cabecera de encino",x,.63f,7.69f,w+.1f,.98f,.087f,wood);
        Box("Colchón forrado",x,.438f,6.61f,w,.205f,2.02f,linen);
        Box("Colcha tejida",x,.555f,6.26f,w+.045f,.06f,1.35f,quilt);
        Box("Caída de colcha",x,.441f,5.584f,w+.045f,.252f,.029f,quilt);
        foreach (float dx in main ? new[] {-.34f,.34f} : new[] {0f})
            Ellipsoid("Almohada de lino",x+dx,.578f,7.31f,.61f,.145f,.386f,linen);
        Box("Buró de encino",x+.98f,.27f,7.26f,.38f,.54f,.44f,wood);
        Box("Frente del cajón",x+.98f,.335f,7.026f,.342f,.219f,.028f,wood);
        Rod("Jaladera del buró",new Vector3(x+.90f,.35f,7),new Vector3(x+1.06f,.35f,7),.021f,brass);
        Lamp(main ? "Foco recámara 1" : "Foco recámara 2",x+.36f,2.66f,6.09f,4.9f);
        if (!main) return;
        Box("Marco de espejo",3.695f,1.5f,6.74f,.071f,1.31f,.69f,wood);
        var mirror = Box("Espejo de vidrio plateado",3.653f,1.5f,6.74f,.022f,1.23f,.61f,chrome);
        mirror.layer = 2;
        mirror.AddComponent<DepartmentMirror>();

        var probe = New("Sonda de reflejo interior",new Vector3(2.1f,1.36f,6.48f)).AddComponent<ReflectionProbe>();
        probe.mode = ReflectionProbeMode.Realtime;
        probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
        probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.AllFacesAtOnce;
        probe.size = new Vector3(3.45f,2.55f,3.48f);
        probe.resolution = 128;
        probe.boxProjection = true;
    }

    private static void BathroomPaint()
    {
        Box("Pintura interior lateral del baño",9.918f,1.4f,6,.006f,2.8f,3.84f,paint);
        Box("Pintura interior bajo ventana del baño",8.75f,.84f,7.918f,2.34f,1.68f,.006f,paint);
        Box("Pintura interior sobre ventana del baño",8.75f,2.53f,7.918f,2.34f,.54f,.006f,paint);
        Box("Pintura interior jamba izquierda del baño",7.88f,1.97f,7.918f,.60f,.58f,.006f,paint);
        Box("Pintura interior jamba derecha del baño",9.67f,1.97f,7.918f,.50f,.58f,.006f,paint);
    }

    private static void Bathroom()
    {
        parent = Group("06 Baño");
        BathroomPaint();
        Box("Mueble lavabo",9.64f,.422f,4.93f,.54f,.844f,.78f,sage);
        Box("Cubierta del lavabo",9.63f,.855f,4.93f,.58f,.064f,.82f,porcelain);
        Ellipsoid("Lavabo cerámico",9.59f,.925f,4.93f,.42f,.168f,.55f,porcelain);
        Ellipsoid("Interior de lavabo",9.56f,1.003f,4.93f,.294f,.014f,.42f,trim);
        Rod("Monomando",new Vector3(9.81f,.93f,4.93f),new Vector3(9.81f,1.11f,4.93f),.036f,chrome);
        Rod("Caño lavabo",new Vector3(9.81f,1.11f,4.93f),new Vector3(9.64f,1.11f,4.93f),.028f,chrome);
        Box("Espejo de lavabo",9.867f,1.50f,4.93f,.029f,.57f,.64f,chrome);
        Box("Cisterna de inodoro",9.732f,.66f,6.1f,.30f,.40f,.43f,porcelain);
        Ellipsoid("Pie del inodoro",9.50f,.215f,6.1f,.389f,.44f,.32f,porcelain);
        Ellipsoid("Taza de inodoro",9.42f,.402f,6.1f,.63f,.255f,.42f,porcelain);
        Ellipsoid("Tapa de inodoro",9.37f,.516f,6.1f,.51f,.055f,.37f,linen);
        Box("Plato de ducha",8.14f,.061f,7.27f,1.11f,.12f,1.28f,porcelain);
        Box("Mampara de cristal",8.71f,1.015f,7.30f,.024f,1.86f,1.13f,glass);
        Box("Perfil de mampara",8.71f,1.013f,7.855f,.045f,1.89f,.044f,trim);
        Rod("Tubo de regadera",new Vector3(7.66f,1.13f,7.53f),new Vector3(7.66f,2.03f,7.53f),.028f,chrome);
        Rod("Brazo de regadera",new Vector3(7.66f,2.03f,7.53f),new Vector3(7.91f,2.03f,7.53f),.026f,chrome);
        Rod("Rociador",new Vector3(7.91f,1.99f,7.53f),new Vector3(7.91f,2.03f,7.53f),.112f,chrome);
        Lamp("Foco baño",8.80f,2.66f,5.8f,4.5f,3.7f);
    }
}




