using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.VFX;

public class VFXAnimationBuild : MonoBehaviour
{
    List<Vector3> positions = new List<Vector3>();
    List<Vector4> colors = new List<Vector4>();

    public void EnqueueBuild(Vector3Int PosStrucure, StructureData structure)
    {

        int index = 0;
        int count = 0;
        for (int z = 0; z < structure.Size_Z; z++)
        {
            for (int y = 0; y < structure.Size_Y; y++)
            {
                for (int x = 0; x < structure.Size_X; x++)
                {
                    BlockType block = structure.Blocks[index++];
                    if (block == BlockType.Air) continue;

                    positions.Add(PosStrucure + new Vector3Int(x, y, z));
                    colors.Add(block.GetColor());
                    count++;
                }
            }
        }
    }
    private void LateUpdate()
    {
        if(positions.Count == 0) return; 
        SetDataParicle(positions.ToArray(), colors.ToArray());
        positions.Clear();
        colors.Clear();
    }

    public VisualEffect vfx;
    GraphicsBuffer colorBuffer;
    GraphicsBuffer positionBuffer;
    public void SetDataParicle(Vector3[] positions, Vector4[] colors)
    {
        positionBuffer?.Release();
        colorBuffer?.Release();
        int particleCount = positions.Length;

        positionBuffer = new GraphicsBuffer(
            GraphicsBuffer.Target.Structured,
            particleCount,
            sizeof(float) * 3
        );
        colorBuffer = new GraphicsBuffer(
            GraphicsBuffer.Target.Structured,
            particleCount,
            sizeof(float) * 4
        );

        positionBuffer.SetData(positions, 0, 0, particleCount);
        colorBuffer.SetData(colors, 0, 0, particleCount);
        vfx.SetGraphicsBuffer("PositionBuffer", positionBuffer);
        vfx.SetGraphicsBuffer("ColorBuffer", colorBuffer);
        vfx.SetInt("SpawnCount", particleCount);
        vfx.SendEvent("OnPlay");
    }
    void OnDestroy()
    {
        positionBuffer?.Release();
        colorBuffer?.Release();
    }
}
