using System;

// Token: 0x02000086 RID: 134
public class Skills
{
	// Token: 0x0600045C RID: 1116 RVA: 0x000061E1 File Offset: 0x000043E1
	public static void add(Skill skill)
	{
		Skills.skills.put(skill.skillId, skill);
	}

	// Token: 0x0600045D RID: 1117 RVA: 0x000061F9 File Offset: 0x000043F9
	public static Skill get(short skillId)
	{
		return (Skill)Skills.skills.get(skillId);
	}

	// Token: 0x040007D1 RID: 2001
	public static MyHashTable skills = new MyHashTable();
}
