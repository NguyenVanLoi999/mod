using System;

// Token: 0x0200003B RID: 59
public abstract class Effect2
{
	// Token: 0x06000271 RID: 625 RVA: 0x00004229 File Offset: 0x00002429
	public virtual void update()
	{
	}

	// Token: 0x06000272 RID: 626 RVA: 0x00004229 File Offset: 0x00002429
	public virtual void paint(mGraphics g)
	{
	}

	// Token: 0x040002DC RID: 732
	public static MyVector vEffect3 = new MyVector();

	// Token: 0x040002DD RID: 733
	public static MyVector vEffect2 = new MyVector();

	// Token: 0x040002DE RID: 734
	public static MyVector vRemoveEffect2 = new MyVector();

	// Token: 0x040002DF RID: 735
	public static MyVector vEffect2Outside = new MyVector();

	// Token: 0x040002E0 RID: 736
	public static MyVector vAnimateEffect = new MyVector();

	// Token: 0x040002E1 RID: 737
	public static MyVector vEffectFeet = new MyVector();
}
