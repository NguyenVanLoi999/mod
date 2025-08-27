using System;

// Token: 0x02000085 RID: 133
public class SkillTemplate
{
	// Token: 0x06000457 RID: 1111 RVA: 0x0000619D File Offset: 0x0000439D
	public bool isBuffToPlayer()
	{
		return this.type == 2;
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x000061AE File Offset: 0x000043AE
	public bool isUseAlone()
	{
		return this.type == 3;
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x000061BF File Offset: 0x000043BF
	public bool isAttackSkill()
	{
		return this.type == 1;
	}

	// Token: 0x0600045A RID: 1114 RVA: 0x000061D0 File Offset: 0x000043D0
	public bool isSkillSpec()
	{
		return this.type == 4;
	}

	// Token: 0x040007C7 RID: 1991
	public sbyte id;

	// Token: 0x040007C8 RID: 1992
	public int classId;

	// Token: 0x040007C9 RID: 1993
	public string name;

	// Token: 0x040007CA RID: 1994
	public int maxPoint;

	// Token: 0x040007CB RID: 1995
	public int manaUseType;

	// Token: 0x040007CC RID: 1996
	public int type;

	// Token: 0x040007CD RID: 1997
	public int iconId;

	// Token: 0x040007CE RID: 1998
	public string[] description;

	// Token: 0x040007CF RID: 1999
	public Skill[] skills;

	// Token: 0x040007D0 RID: 2000
	public string damInfo;
}
