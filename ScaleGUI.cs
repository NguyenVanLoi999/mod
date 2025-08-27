using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000019 RID: 25
public class ScaleGUI
{
	// Token: 0x060000A6 RID: 166 RVA: 0x0000A738 File Offset: 0x00008938
	public static void initScaleGUI()
	{
		Cout.println(string.Concat(new object[]
		{
			"Init Scale GUI: Screen.w=",
			Screen.width,
			" Screen.h=",
			Screen.height
		}));
		ScaleGUI.WIDTH = (float)Screen.width;
		ScaleGUI.HEIGHT = (float)Screen.height;
		ScaleGUI.scaleScreen = false;
		if (Screen.width > 1200)
		{
		}
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x0000A7AC File Offset: 0x000089AC
	public static void BeginGUI()
	{
		if (!ScaleGUI.scaleScreen)
		{
			return;
		}
		ScaleGUI.stack.Add(GUI.matrix);
		Matrix4x4 matrix4x = default(Matrix4x4);
		float num = (float)Screen.width;
		float num2 = (float)Screen.height;
		float num3 = num / num2;
		Vector3 zero = Vector3.zero;
		float num4;
		if (num3 < ScaleGUI.WIDTH / ScaleGUI.HEIGHT)
		{
			num4 = (float)Screen.width / ScaleGUI.WIDTH;
		}
		else
		{
			num4 = (float)Screen.height / ScaleGUI.HEIGHT;
		}
		matrix4x.SetTRS(zero, Quaternion.identity, Vector3.one * num4);
		GUI.matrix *= matrix4x;
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x000042BF File Offset: 0x000024BF
	public static void EndGUI()
	{
		if (!ScaleGUI.scaleScreen)
		{
			return;
		}
		GUI.matrix = ScaleGUI.stack[ScaleGUI.stack.Count - 1];
		ScaleGUI.stack.RemoveAt(ScaleGUI.stack.Count - 1);
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x000042FD File Offset: 0x000024FD
	public static float scaleX(float x)
	{
		if (!ScaleGUI.scaleScreen)
		{
			return x;
		}
		x = x * ScaleGUI.WIDTH / (float)Screen.width;
		return x;
	}

	// Token: 0x060000AA RID: 170 RVA: 0x0000431C File Offset: 0x0000251C
	public static float scaleY(float y)
	{
		if (!ScaleGUI.scaleScreen)
		{
			return y;
		}
		y = y * ScaleGUI.HEIGHT / (float)Screen.height;
		return y;
	}

	// Token: 0x0400005C RID: 92
	public static bool scaleScreen;

	// Token: 0x0400005D RID: 93
	public static float WIDTH;

	// Token: 0x0400005E RID: 94
	public static float HEIGHT;

	// Token: 0x0400005F RID: 95
	private static List<Matrix4x4> stack = new List<Matrix4x4>();
}
