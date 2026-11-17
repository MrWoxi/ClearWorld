using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static BuildGrid;
using Random = UnityEngine.Random;


public class BuildRules : MonoBehaviour 
{
    [SerializeField] private StructureData[] DataObjects;
    [SerializeField] private List<BiomRegion> BiomRegions;
    [SerializeField] public StructureData AirStructure;
    [SerializeField] public StructureData ErroreStructure;

    private PlaneManager planeManager;
    bool[] IsHouse;
    BuildAnimator animator;

    private void Awake()
    {
        if (!AirStructure)
            AirStructure = GetStructureFromType(TypeStructure.Air);

        if (!ErroreStructure)
            ErroreStructure = GetStructureFromType(TypeStructure.Air);

        IsHouse = new bool[countStructureInArea];
        animator = GetComponent<BuildAnimator>();

    }
    public bool AddHouse(int index)
    {
        if (IsHouse[index] == true)
        {
            return false;
        }
        IsHouse[index] = true;
        return true;

    }
    public bool RemoveHouse(int index)
    {
        if (IsHouse[index] == false)
        {
            return false;
        }
        IsHouse[index] = false;
        return true;
    }
    public StructureData[] GetUpdateCells()
    {
        StructureData[] cells = new StructureData[countStructureInArea];

        Queue<int> resize = new Queue<int>();
        List<StructureData>[] variants = new List<StructureData>[countStructureInArea];

        bool[] IsResize = new bool[countStructureInArea];
        Array.Fill(IsResize, true);

        for (int i = 0; i < countStructureInArea; i++)
        {
            if (IsHouse[i] == false)
            {
                variants[i] = new List<StructureData>
                {
                    AirStructure
                };
                continue;
            }

            XYZ(i, out int xL, out int yL, out int zL);
            List<StructureData> resultVariant = new List<StructureData>(DataObjects);
            resultVariant.Remove(AirStructure);
            foreach (Vector3Int dir in Dirs)
            {
                int xN = xL + dir.x;
                int yN = yL + dir.y;
                int zN = zL + dir.z;

                bool isHome = false;
                if (xN < 0 || xN >= size.x ||
                    yN >= size.y ||
                    zN < 0 || zN >= size.z)
                {
                    isHome = false;
                }
                else if (yN < 0)
                {
                    isHome = true;

                }
                else
                {
                    int index = GetIndex(xN, yN, zN);
                    isHome = IsHouse[index];
                }

                if (isHome == false) continue;


                Face myFace = DirToFace(dir);
                for (int k = resultVariant.Count - 1; k >= 0; k--)
                {
                    var faces = resultVariant[k].Faces;

                    bool ok = isHome
                        ? faces.IsNotEmpty(myFace)
                        : faces.IsUniformFull(myFace, false);

                    if (!ok) resultVariant.RemoveAt(k);
                }

            }
            variants[i] = resultVariant;
            resize.Enqueue(i);
        }


        while (true)
        {
            int countMinVariant = int.MaxValue;
            int indexMinVariant = -1;
            for (int i = 0; i < countStructureInArea; i++)
                if (IsResize[i])
                {
                    if (variants[i].Count < countMinVariant)
                    {
                        countMinVariant = variants[i].Count;
                        indexMinVariant = i;

                    }
                }
            if (countMinVariant == 0)
            {
                variants[indexMinVariant] = new List<StructureData> { ErroreStructure };
            }

            if (indexMinVariant == -1) break;

            StructureData NewS = GetRandomModule(variants[indexMinVariant], indexMinVariant);
            variants[indexMinVariant].Clear();
            variants[indexMinVariant].Add(NewS);
            IsResize[indexMinVariant] = false;
            resize.Enqueue(indexMinVariant);


            while (resize.Count > 0)
            {
                var currentIndex = resize.Dequeue();
                if (variants[currentIndex].Count == 0) continue;

                if (variants[currentIndex][0] == ErroreStructure) continue;

                XYZ(currentIndex, out int xL, out int yL, out int zL);

                foreach (Vector3Int dir in Dirs)
                {
                    int xN = xL + dir.x;
                    int yN = yL + dir.y;
                    int zN = zL + dir.z;
                    int index = GetIndex(xN, yN, zN);


                    if (xN < 0 || xN >= size.x ||
                        yN < 0 || yN >= size.y ||
                        zN < 0 || zN >= size.z)
                        continue;
                    if (IsHouse[index] != true) continue;

                    Face myFace = DirToFace(dir);
                    Face theirFace = OppositeFace(dir);

                    List<StructureData> neighborVariants = variants[index];
                    List<StructureData> resultVariant = new List<StructureData>();

                    foreach (StructureData neighbor in neighborVariants)
                    {
                        foreach (StructureData current in variants[currentIndex])
                        {
                            if (current.Faces.Accordance(myFace, neighbor.Faces, theirFace))
                            {
                                resultVariant.Add(neighbor);
                                break;
                            }
                        }
                    }
                    if (resultVariant.Count == 0)
                    {
                        variants[index] = new List<StructureData> { ErroreStructure };
                    }

                    if (resultVariant.Count != neighborVariants.Count)
                    {
                        variants[index] = resultVariant;
                        resize.Enqueue(index);
                    }
                }
            }
        }


        for (int i = 0; i < countStructureInArea; i++)
        {
            var newModule = GetRandomModule(variants[i], i);
            cells[i] = newModule;
        }
        return cells;
    }
    private StructureData GetRandomModule(List<StructureData> modules, int index)
    {
        StructureData lastModul = animator.cells[index];
        if (modules.Count == 0) return ErroreStructure;
        if (modules.Count == 1)
        {
            return modules[0];
        }
        else if(modules.Contains(lastModul))
        {
            return lastModul;
        }
        else
        {

            float[] Weight = new float[modules.Count];

            {

                int i = 0;
                foreach (StructureData m in modules)
                {
                    Weight[i] = m.Weight;
                    foreach (BiomRegion region in BiomRegions)
                    {

                        if (!InRegion(region, index)) continue;

                        foreach (TypeStructure t in m.Types)
                        {
                            if (region.Biom.WeightMultiplicator.TryGetValue(t, out float multiplier))
                                Weight[i] *= multiplier;
                        }

                    }
                    i++;
                }
            }


            float SumWeight = 0;
            for (int i = 0; i < modules.Count; i++)
            {
                SumWeight += Weight[i];
            }
            float k = Random.Range(0, SumWeight);
            float LokalSum = 0;
            for (int i = 0; i < modules.Count; i++)
            {

                LokalSum += Weight[i];

                if (LokalSum > k)
                {
                    return modules[i];
                }
            }
        }
        int n = Random.Range(0, modules.Count);
        return modules[n];
    }
    private static readonly Vector3Int[] Dirs =
{
    new Vector3Int( 1, 0, 0), new Vector3Int(-1, 0, 0),
    new Vector3Int( 0, 1, 0), new Vector3Int( 0,-1, 0),
    new Vector3Int( 0, 0, 1), new Vector3Int( 0, 0,-1),
};
    public static Face DirToFace(Vector3Int dir)
    {
        for (int i = 0; i < Dirs.Length; i++)
            if (Dirs[i] == dir)
                return (Face)i;

        throw new System.ArgumentException($"Неизвестное направление: {dir}");
    }
    public static Face OppositeFace(Vector3Int dir)
    {
        return DirToFace(-dir);
    }
    private StructureData GetStructureFromType(TypeStructure t)
    {
        foreach (StructureData s in DataObjects)
            if (s.Types.Contains(t)) return s;
        return null;
    }
    private bool InRegion(BiomRegion r, int index)
    {
        XYZ(index, out int x, out int y, out int z);
        bool InRegion = x >= r.Start.x && x < r.End.x &&
       y >= r.Start.y && y < r.End.y &&
       z >= r.Start.z && z < r.End.z;
        return InRegion;
    }
    //Всё что ниже писал не я 

    [Header("Загрузка из папки")]
    [SerializeField] private DefaultAsset structuresFolder;   // перетащи папку из Project
    [SerializeField] private string nameFilter = "";          // необязательно: только имена с этим текстом

    [ContextMenu("Load structures from folder")]
    private void LoadFromFolder()
    {
        if (structuresFolder == null)
        {
            Debug.LogWarning("Перетащи папку со структурами в поле Structures Folder");
            return;
        }

        string folder = AssetDatabase.GetAssetPath(structuresFolder);
        string[] guids = AssetDatabase.FindAssets("t:StructureData", new[] { folder });

        var list = new List<StructureData>();
        foreach (string guid in guids)
        {
            var asset = AssetDatabase.LoadAssetAtPath<StructureData>(AssetDatabase.GUIDToAssetPath(guid));
            if (asset == null) continue;
            if (nameFilter != "" && !asset.name.Contains(nameFilter)) continue;
            list.Add(asset);
        }

        Undo.RecordObject(this, "Load structures");
        DataObjects = list.ToArray();
        EditorUtility.SetDirty(this);
        Debug.Log($"Загружено структур: {list.Count}");
    }



}
