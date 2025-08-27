using System;

// Token: 0x02000059 RID: 89
public class EffectPaint
{
	// Token: 0x06000307 RID: 775 RVA: 0x00005650 File Offset: 0x00003850
	public int getImgId()
	{
		return this.effCharPaint.arrEfInfo[this.index].idImg;
	}

	// Token: 0x04000506 RID: 1286
	public int index;

	// Token: 0x04000507 RID: 1287
	public Mob eMob;

	// Token: 0x04000508 RID: 1288
	public global::Char eChar;

	// Token: 0x04000509 RID: 1289
	public EffectCharPaint effCharPaint;

	// Token: 0x0400050A RID: 1290
	public bool isFly;
}
