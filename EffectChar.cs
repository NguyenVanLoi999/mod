using System;

// Token: 0x02000055 RID: 85
public class EffectChar
{
	// Token: 0x060002F7 RID: 759 RVA: 0x0000555D File Offset: 0x0000375D
	public EffectChar(short templateId, int timeStart, int timeLenght, short param)
	{
		this.template = EffectChar.effTemplates[(int)templateId];
		this.timeStart = timeStart;
		this.timeLenght = timeLenght / 1000;
		this.param = param;
	}

	// Token: 0x040004F6 RID: 1270
	public static EffectTemplate[] effTemplates;

	// Token: 0x040004F7 RID: 1271
	public static sbyte EFF_ME;

	// Token: 0x040004F8 RID: 1272
	public static sbyte EFF_FRIEND = 1;

	// Token: 0x040004F9 RID: 1273
	public int timeStart;

	// Token: 0x040004FA RID: 1274
	public int timeLenght;

	// Token: 0x040004FB RID: 1275
	public short param;

	// Token: 0x040004FC RID: 1276
	public EffectTemplate template;
}
