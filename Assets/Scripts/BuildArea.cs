using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;
public class BuildArea : MonoBehaviour
{

    [SerializeField] private StructureData[] DataObjects;
    [SerializeField] public PlaneManager planeManager;
    [SerializeField] private Vector3Int Size;
    [SerializeField] private List<BiomRegion> BiomRegions;
    [SerializeField] StructureData AirStructure;
    [SerializeField] StructureData ErroreStructure;
    Vector3Int StartPositions;


    private int sizeModul = 16;
    int countVoxelInStructure;

    StructureData[] Shown;
    StructureData[] Cells;
    bool[] IsUpdate;
    bool[] IsHouse;

    private void Start()
    {
        StartPositions = Vector3Int.FloorToInt(transform.position);
        if (!AirStructure)
            AirStructure = GetStructureFromType(TypeStructure.Air);

        if (!ErroreStructure)
            ErroreStructure = GetStructureFromType(TypeStructure.Air);

        countVoxelInStructure = Size.x * Size.y * Size.z;
        Cells = new StructureData[countVoxelInStructure];
        Shown = new StructureData[countVoxelInStructure];
        Array.Fill(Shown, AirStructure);
        IsHouse = new bool[countVoxelInStructure];
        IsUpdate = new bool[countVoxelInStructure];
    }

    private bool AddHouse(Vector3Int posCell)
    {
        if (IsHouse[GetIndex(posCell)] == true)
        {
            return false;
        }
        IsHouse[GetIndex(posCell)] = true;
        return true;

    }
    private bool RemoveHouse(Vector3Int posCell)
    {
        if (IsHouse[GetIndex(posCell)] == false)
        {
            return false;
        }
        IsHouse[GetIndex(posCell)] = false;
        return true;
    }
    private bool RespawnHouse(Vector3Int posCell)
    {
        Queue<int> resize = new Queue<int>();
        List<StructureData>[] variants = new List<StructureData>[countVoxelInStructure];

        bool[] IsResize = new bool[countVoxelInStructure];
        Array.Fill(IsResize, true);

        for (int i = 0; i < countVoxelInStructure; i++)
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

                bool isHome;
                if (xN < 0 || xN >= Size.x ||
                    yN >= Size.y ||
                    zN < 0 || zN >= Size.z)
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
            for (int i = 0; i < countVoxelInStructure; i++)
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
                if (variants[currentIndex][0] == ErroreStructure) continue;

                XYZ(currentIndex, out int xL, out int yL, out int zL);

                foreach (Vector3Int dir in Dirs)
                {
                    int xN = xL + dir.x;
                    int yN = yL + dir.y;
                    int zN = zL + dir.z;


                    if (xN < 0 || xN >= Size.x ||
                        yN < 0 || yN >= Size.y ||
                        zN < 0 || zN >= Size.z)
                        continue;

                    int index = GetIndex(xN, yN, zN);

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


        for (int i = 0; i < countVoxelInStructure; i++)
        {
            var newModule = GetRandomModule(variants[i], i);
            if (Cells[i] != newModule)
            {
                Cells[i] = newModule;
                IsUpdate[i] = true;
            }

        }
        return true;
    }
    private StructureData GetRandomModule(List<StructureData> modules, int index)
    {
        if (modules.Count == 0) return DataObjects[DataObjects.Length - 1];
        if (modules.Count == 1)
        {
            return modules[0];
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

    public void SpawnStructur(RaycastHit hit)
    {
        Vector3Int posCell = Vector3Int.FloorToInt(
            ((hit.point + hit.normal * 8f) - StartPositions) / sizeModul);

        if (GetIsOut(posCell)) return;
        if (!AddHouse(posCell)) return;
        if (!RespawnHouse(posCell)) return;

        BuildVisual(hit.point);
    }

    public void DeleteStructur(RaycastHit hit)
    {
        Vector3Int posCell = Vector3Int.FloorToInt(
            ((hit.point - hit.normal * 8f) - StartPositions) / sizeModul);

        if (GetIsOut(posCell)) return;
        if (!RemoveHouse(posCell)) return;
        if (!RespawnHouse(posCell)) return;

        RemoveVisual(hit.point);
    }
    private void BuildVisual(Vector3 posCell)
    {
        var positions = new List<Vector3Int>();
        var structures = new List<StructureData>();
        var oldStructures = new List<StructureData>();

        for (int i = 0; i < IsUpdate.Length; i++)
        {
            if (!IsUpdate[i]) continue;

            positions.Add(StartPositions + GetVector3IntFromIndex(i) * sizeModul);
            oldStructures.Add(Shown[i]);
            structures.Add(Cells[i]);
        }

        float[] durations = new float[positions.Count];
        for (int i = 0; i < positions.Count; i++)
        {
            durations[i] = planeManager._VFXAnimationBuild.EnqueueBuild(positions[i], structures[i], oldStructures[i], posCell, 0.1f) - 0.01f;
        }

        for (int i = 0; i < positions.Count; i++)
        {
            StartCoroutine(SpawnStructure(positions[i], structures[i], durations[i]));
        }
        Array.Clear(IsUpdate, 0, IsUpdate.Length);
    }

    private void RemoveVisual(Vector3 posCell)
    {
        var positions = new List<Vector3Int>();
        var structures = new List<StructureData>();
        var oldStructures = new List<StructureData>();


        for (int i = 0; i < IsUpdate.Length; i++)
        {
            if (!IsUpdate[i]) continue;

            positions.Add(StartPositions + GetVector3IntFromIndex(i) * sizeModul);
            oldStructures.Add(Shown[i]);
            structures.Add(Cells[i]);
        }

        for (int i = 0; i < positions.Count; i++)
        {
            planeManager._VFXAnimationBuild.EnqueueRemove(positions[i], structures[i], oldStructures[i], posCell, 0.1f);
        }

        for (int i = 0; i < positions.Count; i++)
        {
            planeManager.chunkManager.ReplaceOnStructure(positions[i], structures[i]);
            Shown[GetIndex((positions[i] - StartPositions) / sizeModul)] = structures[i];
        }
        Array.Clear(IsUpdate, 0, IsUpdate.Length);
    }
    private IEnumerator SpawnStructure(Vector3Int position, StructureData structuresData, float delay)
    {
        yield return new WaitForSeconds(delay);
        int index = GetIndex((position - StartPositions) / sizeModul);
        if (Shown[index] == Cells[index]) yield break;
        planeManager.chunkManager.ReplaceOnStructure(position, Cells[index]);
        Shown[index] = Cells[index];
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
    private bool GetIsOut(Vector3Int posCell)
    {
        return (
            posCell.x < 0 || posCell.x >= Size.x ||
            posCell.y < 0 || posCell.y >= Size.y ||
            posCell.z < 0 || posCell.z >= Size.z
            );
    }
    public void XYZ(int index, out int x, out int y, out int z)
    {
        x = index % Size.x;
        y = (index / Size.x) % Size.y;
        z = index / (Size.x * Size.y);
    }
    public Vector3Int GetVector3IntFromIndex(int index)
    {
        int x = index % Size.x;
        int y = (index / Size.x) % Size.y;
        int z = index / (Size.x * Size.y);
        return new Vector3Int(x, y, z);
    }
    public int GetIndex(int x, int y, int z) => x + y * Size.x + z * Size.x * Size.y;
    public int GetIndex(Vector3Int pos) => pos.x + pos.y * Size.x + pos.z * Size.x * Size.y;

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

    //Всё что ниже писал не я 

#if UNITY_EDITOR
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


#endif

    [Header("Отрисовка области")]
    [SerializeField] private bool drawArea = true;
    [SerializeField] private bool drawCells = false;   // сетка ячеек (тяжело при большом Size)
    [SerializeField] private Color areaColor = Color.cyan;
    [SerializeField] private Color houseColor = new Color(1f, 0.5f, 0f, 0.4f);

    private void OnDrawGizmos()
    {
        if (!drawArea) return;

        // sizeModul = 16 по умолчанию, но поле приватное и в редакторе уже задано
        Vector3 cell = Vector3.one * sizeModul;
        Vector3 total = new Vector3(Size.x, Size.y, Size.z) * sizeModul;
        Vector3 origin = StartPositions;

        // общая рамка области
        Gizmos.color = areaColor;
        Gizmos.DrawWireCube(origin + total * 0.5f, total);

        // сетка ячеек
        if (drawCells)
        {
            Gizmos.color = new Color(areaColor.r, areaColor.g, areaColor.b, 0.25f);
            for (int z = 0; z < Size.z; z++)
                for (int y = 0; y < Size.y; y++)
                    for (int x = 0; x < Size.x; x++)
                        Gizmos.DrawWireCube(origin + new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * sizeModul, cell);
        }

        // ячейки, помеченные как дом (IsHouse создаётся в Start, поэтому только в Play Mode)
        if (IsHouse != null && IsHouse.Length == Size.x * Size.y * Size.z)
        {
            Gizmos.color = houseColor;
            for (int i = 0; i < IsHouse.Length; i++)
            {
                if (!IsHouse[i]) continue;
                Vector3Int p = GetVector3IntFromIndex(i);
                Gizmos.DrawCube(origin + (new Vector3(p.x, p.y, p.z) + Vector3.one * 0.5f) * sizeModul, cell);
            }
        }
    }
}