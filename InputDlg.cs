using System;

// Token: 0x020000B2 RID: 178
public class InputDlg : Dialog
{
	// Token: 0x060007F6 RID: 2038 RVA: 0x000727D0 File Offset: 0x000709D0
	public InputDlg()
	{
		this.padLeft = 40;
		if (GameCanvas.w <= 176)
		{
			this.padLeft = 10;
		}
		this.tfInput = new TField();
		this.tfInput.x = this.padLeft + 10;
		this.tfInput.y = GameCanvas.h - mScreen.ITEM_HEIGHT - 43;
		this.tfInput.width = GameCanvas.w - 2 * (this.padLeft + 10);
		this.tfInput.height = mScreen.ITEM_HEIGHT + 2;
		this.tfInput.isFocus = true;
		this.right = this.tfInput.cmdClear;
	}

	// Token: 0x060007F7 RID: 2039 RVA: 0x00072888 File Offset: 0x00070A88
	public void show(string info, Command ok, int type)
	{
		this.tfInput.setText(string.Empty);
		this.tfInput.setIputType(type);
		this.info = mFont.tahoma_8b.splitFontArray(info, GameCanvas.w - this.padLeft * 2);
		this.left = new Command(mResources.CLOSE, GameCanvas.gI(), 8882, null);
		this.center = ok;
		this.show();
	}

	// Token: 0x060007F8 RID: 2040 RVA: 0x000728F8 File Offset: 0x00070AF8
	public override void paint(mGraphics g)
	{
		GameCanvas.paintz.paintInputDlg(g, this.padLeft, GameCanvas.h - 77 - mScreen.cmdH, GameCanvas.w - this.padLeft * 2, 69, this.info);
		this.tfInput.paint(g);
		base.paint(g);
	}

	// Token: 0x060007F9 RID: 2041 RVA: 0x000078E1 File Offset: 0x00005AE1
	public override void keyPress(int keyCode)
	{
		this.tfInput.keyPressed(keyCode);
		base.keyPress(keyCode);
	}

	// Token: 0x060007FA RID: 2042 RVA: 0x000078F7 File Offset: 0x00005AF7
	public override void update()
	{
		this.tfInput.update();
		base.update();
	}

	// Token: 0x060007FB RID: 2043 RVA: 0x0000790A File Offset: 0x00005B0A
	public override void show()
	{
		GameCanvas.currentDialog = this;
	}

	// Token: 0x060007FC RID: 2044 RVA: 0x000068A2 File Offset: 0x00004AA2
	public void hide()
	{
		GameCanvas.endDlg();
	}

	// Token: 0x04000F37 RID: 3895
	protected string[] info;

	// Token: 0x04000F38 RID: 3896
	public TField tfInput;

	// Token: 0x04000F39 RID: 3897
	private int padLeft;
}
