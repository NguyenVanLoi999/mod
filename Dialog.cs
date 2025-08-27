using System;

// Token: 0x020000A8 RID: 168
public abstract class Dialog
{
	// Token: 0x06000712 RID: 1810 RVA: 0x00062280 File Offset: 0x00060480
	public virtual void paint(mGraphics g)
	{
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
		GameCanvas.paintz.paintTabSoft(g);
		GameCanvas.paintz.paintCmdBar(g, this.left, this.center, this.right);
	}

	// Token: 0x06000713 RID: 1811 RVA: 0x000622DC File Offset: 0x000604DC
	public virtual void keyPress(int keyCode)
	{
		switch (keyCode + 7)
		{
		case 0:
			goto IL_00D2;
		case 1:
			goto IL_00BF;
		case 2:
			goto IL_00E5;
		default:
			if (keyCode == -39)
			{
				goto IL_008C;
			}
			if (keyCode != -38)
			{
				if (keyCode == -22)
				{
					goto IL_00D2;
				}
				if (keyCode == -21)
				{
					goto IL_00BF;
				}
				if (keyCode == -27)
				{
					return;
				}
				if (keyCode != 10)
				{
					return;
				}
				goto IL_00E5;
			}
			break;
		case 5:
			goto IL_008C;
		case 6:
			break;
		}
		GameCanvas.keyHold[(!Main.isPC) ? 2 : 21] = true;
		GameCanvas.keyPressed[(!Main.isPC) ? 2 : 21] = true;
		return;
		IL_008C:
		GameCanvas.keyHold[(!Main.isPC) ? 8 : 22] = true;
		GameCanvas.keyPressed[(!Main.isPC) ? 8 : 22] = true;
		return;
		IL_00BF:
		GameCanvas.keyHold[12] = true;
		GameCanvas.keyPressed[12] = true;
		return;
		IL_00D2:
		GameCanvas.keyHold[13] = true;
		GameCanvas.keyPressed[13] = true;
		return;
		IL_00E5:
		GameCanvas.keyHold[(!Main.isPC) ? 5 : 25] = true;
		GameCanvas.keyPressed[(!Main.isPC) ? 5 : 25] = true;
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x00062404 File Offset: 0x00060604
	public virtual void update()
	{
		if (this.center != null && (GameCanvas.keyPressed[(!Main.isPC) ? 5 : 25] || mScreen.getCmdPointerLast(this.center)))
		{
			GameCanvas.keyPressed[(!Main.isPC) ? 5 : 25] = false;
			GameCanvas.isPointerClick = false;
			mScreen.keyTouch = -1;
			GameCanvas.isPointerJustRelease = false;
			if (this.center != null)
			{
				this.center.performAction();
			}
			mScreen.keyTouch = -1;
		}
		if (this.left != null && (GameCanvas.keyPressed[12] || mScreen.getCmdPointerLast(this.left)))
		{
			GameCanvas.keyPressed[12] = false;
			GameCanvas.isPointerClick = false;
			mScreen.keyTouch = -1;
			GameCanvas.isPointerJustRelease = false;
			if (this.left != null)
			{
				this.left.performAction();
			}
			mScreen.keyTouch = -1;
		}
		if (this.right != null && (GameCanvas.keyPressed[13] || mScreen.getCmdPointerLast(this.right)))
		{
			GameCanvas.keyPressed[13] = false;
			GameCanvas.isPointerClick = false;
			GameCanvas.isPointerJustRelease = false;
			mScreen.keyTouch = -1;
			if (this.right != null)
			{
				this.right.performAction();
			}
			mScreen.keyTouch = -1;
		}
		GameCanvas.clearKeyPressed();
		GameCanvas.clearKeyHold();
	}

	// Token: 0x06000715 RID: 1813 RVA: 0x00004229 File Offset: 0x00002429
	public virtual void show()
	{
	}

	// Token: 0x04000D01 RID: 3329
	public Command left;

	// Token: 0x04000D02 RID: 3330
	public Command center;

	// Token: 0x04000D03 RID: 3331
	public Command right;

	// Token: 0x04000D04 RID: 3332
	private int lenCaption;
}
