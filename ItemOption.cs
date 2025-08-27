using System;

// Token: 0x02000065 RID: 101
public class ItemOption
{
	// Token: 0x060003AA RID: 938 RVA: 0x00003C34 File Offset: 0x00001E34
	public ItemOption()
	{
	}

	// Token: 0x060003AB RID: 939 RVA: 0x00023984 File Offset: 0x00021B84
	public ItemOption(int optionTemplateId, int param)
	{
		if (optionTemplateId == 22)
		{
			optionTemplateId = 6;
			param *= 1000;
		}
		if (optionTemplateId == 23)
		{
			optionTemplateId = 7;
			param *= 1000;
		}
		this.param = param;
		this.optionTemplate = GameScr.gI().iOptionTemplates[optionTemplateId];
	}

	// Token: 0x060003AC RID: 940 RVA: 0x00005A63 File Offset: 0x00003C63
	public string getOptionString()
	{
		return NinjaUtil.replace(this.optionTemplate.name, "#", this.param + string.Empty);
	}

	// Token: 0x060003AD RID: 941 RVA: 0x00005A8F File Offset: 0x00003C8F
	public string getOptionName()
	{
		return NinjaUtil.replace(this.optionTemplate.name, "+#", string.Empty);
	}

	// Token: 0x060003AE RID: 942 RVA: 0x00005AAB File Offset: 0x00003CAB
	public string getOptiongColor()
	{
		return NinjaUtil.replace(this.optionTemplate.name, "$", string.Empty);
	}

	// Token: 0x04000632 RID: 1586
	public int param;

	// Token: 0x04000633 RID: 1587
	public sbyte active;

	// Token: 0x04000634 RID: 1588
	public sbyte activeCard;

	// Token: 0x04000635 RID: 1589
	public ItemOptionTemplate optionTemplate;
}
