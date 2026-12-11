using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static partial class DepartmentBuilder
{
    private static void Beetle()
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(NewBeetleImport.PrefabPath);
        if (prefab==null) throw new InvalidOperationException("Importa el prefab FBX del New Beetle antes de regenerar.");
        var vehicle=(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);
        vehicle.name="Volkswagen New Beetle rosa";
        vehicle.transform.position=new Vector3(12.08f,0,3.11f);
    }

    private static GameObject GridMesh(string name,string asset,Material mat,int columns,int rows,
                                       Func<float,float,Vector3> point,bool reverse)
    {
        string path=Art+"/Models/"+asset+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        Vector3 pivot=parent.position;
        {
            bool create = mesh == null;
            var vertices=new List<Vector3>((columns+1)*(rows+1));
            var uv=new List<Vector2>(vertices.Capacity);
            var triangles=new List<int>(6*columns*rows);
            int stride=columns+1;
            for (int y=0;y<=rows;y++)
            for (int x=0;x<=columns;x++)
            {
                Vector2 t=new((float)x/columns,(float)y/rows);
                vertices.Add(point(t.x,t.y)-pivot);
                uv.Add(t);
                if (x==columns || y==rows) continue;
                int i=y*stride+x;
                if (reverse) triangles.AddRange(new[] {i,i+stride,i+1,i+1,i+stride,i+stride+1});
                else triangles.AddRange(new[] {i,i+1,i+stride,i+1,i+stride+1,i+stride});
            }
            if (create) mesh=new Mesh { name=asset };
            else mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            if (create) AssetDatabase.CreateAsset(mesh,path);
            else EditorUtility.SetDirty(mesh);
        }

        GameObject item=New(name,pivot);
        item.AddComponent<MeshFilter>().sharedMesh=mesh;
        item.AddComponent<MeshRenderer>().sharedMaterial=mat;
        return item;
    }
}


