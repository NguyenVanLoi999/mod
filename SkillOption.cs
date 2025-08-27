using System;

// Token: 0x02000082 RID: 130
public class SkillOption
{
	// Token: 0x06000453 RID: 1107 RVA: 0x000291CC File Offset: 0x000273CC
	public string getOptionString()
	{
		if (this.optionString == null)
		{
			this.optionString = NinjaUtil.replace(this.optionTemplate.name, "#", string.Empty + this.param);
		}
		return this.optionString;
	}

	// Token: 0x040007BD RID: 1981
	public int param;

	// Token: 0x040007BE RID: 1982
	public SkillOptionTemplate optionTemplate;

	// Token: 0x040007BF RID: 1983
	public string optionString;
}
