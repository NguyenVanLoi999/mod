using System;

// Token: 0x02000058 RID: 88
public class EffectManager : MyVector
{
	// Token: 0x060002FC RID: 764 RVA: 0x0001D02C File Offset: 0x0001B22C
	public void updateAll()
	{
		for (int i = base.size() - 1; i >= 0; i--)
		{
			Effect_End effect_End = (Effect_End)base.elementAt(i);
			if (effect_End != null)
			{
				effect_End.update();
				if (effect_End.isRemove)
				{
					base.removeElementAt(i);
				}
			}
		}
	}

	// Token: 0x060002FD RID: 765 RVA: 0x0000559E File Offset: 0x0000379E
	public static void update()
	{
		EffectManager.hiEffects.updateAll();
		EffectManager.mid_2Effects.updateAll();
		EffectManager.midEffects.updateAll();
		EffectManager.lowEffects.updateAll();
	}

	// Token: 0x060002FE RID: 766 RVA: 0x0001D080 File Offset: 0x0001B280
	public void paintAll(mGraphics g)
	{
		for (int i = 0; i < base.size(); i++)
		{
			Effect_End effect_End = (Effect_End)base.elementAt(i);
			if (effect_End != null && !effect_End.isRemove)
			{
				((Effect_End)base.elementAt(i)).paint(g);
			}
		}
	}

	// Token: 0x060002FF RID: 767 RVA: 0x0001D0D4 File Offset: 0x0001B2D4
	public void removeAll()
	{
		for (int i = base.size() - 1; i >= 0; i--)
		{
			Effect_End effect_End = (Effect_End)base.elementAt(i);
			if (effect_End != null)
			{
				effect_End.isRemove = true;
				base.removeElementAt(i);
			}
		}
	}

	// Token: 0x06000300 RID: 768 RVA: 0x000055C8 File Offset: 0x000037C8
	public static void remove()
	{
		EffectManager.hiEffects.removeAll();
		EffectManager.lowEffects.removeAll();
		EffectManager.midEffects.removeAll();
		EffectManager.mid_2Effects.removeAll();
	}

	// Token: 0x06000301 RID: 769 RVA: 0x000055F2 File Offset: 0x000037F2
	public static void addHiEffect(Effect_End eff)
	{
		EffectManager.hiEffects.addElement(eff);
	}

	// Token: 0x06000302 RID: 770 RVA: 0x000055FF File Offset: 0x000037FF
	public static void addMidEffects(Effect_End eff)
	{
		EffectManager.midEffects.addElement(eff);
	}

	// Token: 0x06000303 RID: 771 RVA: 0x0000560C File Offset: 0x0000380C
	public static void addMid_2Effects(Effect_End eff)
	{
		EffectManager.mid_2Effects.addElement(eff);
	}

	// Token: 0x06000304 RID: 772 RVA: 0x00005619 File Offset: 0x00003819
	public static void addLowEffect(Effect_End eff)
	{
		EffectManager.lowEffects.addElement(eff);
	}

	// Token: 0x04000502 RID: 1282
	public static EffectManager lowEffects = new EffectManager();

	// Token: 0x04000503 RID: 1283
	public static EffectManager mid_2Effects = new EffectManager();

	// Token: 0x04000504 RID: 1284
	public static EffectManager midEffects = new EffectManager();

	// Token: 0x04000505 RID: 1285
	public static EffectManager hiEffects = new EffectManager();
}
