using System;

// Token: 0x020000C8 RID: 200
public class SplashScr : mScreen
{
	// Token: 0x06000A31 RID: 2609 RVA: 0x0000858C File Offset: 0x0000678C
	public SplashScr()
	{
		SplashScr.instance = this;
	}

	// Token: 0x06000A32 RID: 2610 RVA: 0x000085A2 File Offset: 0x000067A2
	public static void loadSplashScr()
	{
		SplashScr.splashScrStat = 0;
	}

	// Token: 0x06000A33 RID: 2611 RVA: 0x0009D4AC File Offset: 0x0009B6AC
	public override void update()
	{
		SplashScr.splashScrStat++;
		if (SplashScr.splashScrStat == 30 && !this.isCheckConnect)
		{
			this.isCheckConnect = true;
			if (Rms.loadRMSInt("serverchat") != -1)
			{
				GameScr.isPaintChatVip = Rms.loadRMSInt("serverchat") == 0;
			}
			if (Rms.loadRMSInt("isPlaySound") != -1)
			{
				GameCanvas.isPlaySound = Rms.loadRMSInt("isPlaySound") == 1;
			}
			if (GameCanvas.isPlaySound)
			{
				SoundMn.gI().loadSound(TileMap.mapID);
			}
			SoundMn.gI().getStrOption();
			ServerListScreen.loadIP();
		}
		if (SplashScr.splashScrStat >= 150)
		{
			if (Session_ME.gI().isConnected())
			{
				ServerListScreen.loadScreen = true;
				GameCanvas.serverScreen.switchToMe();
			}
			else
			{
				mSystem.onDisconnected();
				if (GameCanvas.serverScreen == null)
				{
					GameCanvas.serverScreen = new ServerListScreen();
				}
				GameCanvas.serverScreen.switchToMe();
			}
		}
		ServerListScreen.updateDeleteData();
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x0009D5C0 File Offset: 0x0009B7C0
	public static void loadIP()
	{
		Res.err(">>>>>loadIP:  svselect == " + Rms.loadRMSInt(ServerListScreen.RMS_svselect));
		ServerListScreen.SetIpSelect(Rms.loadRMSInt(ServerListScreen.RMS_svselect), false);
		if (ServerListScreen.ipSelect == -1)
		{
			Res.err(">>>loadIP:  svselect == -1");
			if ((int)ServerListScreen.serverPriority == -1)
			{
				ServerListScreen.SetIpSelect((int)ServerListScreen.serverPriority, true);
			}
			else
			{
				ServerListScreen.SetIpSelect((int)ServerListScreen.serverPriority, true);
			}
		}
		ServerListScreen.ConnectIP();
	}

	// Token: 0x06000A35 RID: 2613 RVA: 0x0009D640 File Offset: 0x0009B840
	public override void paint(mGraphics g)
	{
		if (SplashScr.imgLogo != null && SplashScr.splashScrStat < 30)
		{
			g.setColor(16777215);
			g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
			g.drawImage(SplashScr.imgLogo, GameCanvas.w / 2, GameCanvas.h / 2, 3);
		}
		if (SplashScr.nData != -1)
		{
			g.setColor(0);
			g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
			g.drawImage(LoginScr.imgTitle, GameCanvas.w / 2, GameCanvas.h / 2 - 24, StaticObj.BOTTOM_HCENTER);
			GameCanvas.paintShukiren(GameCanvas.hw, GameCanvas.h / 2 + 24, g);
			mFont.tahoma_7b_white.drawString(g, mResources.downloading_data + SplashScr.nData * 100 / SplashScr.maxData + "%", GameCanvas.w / 2, GameCanvas.h / 2, 2);
		}
		else if (SplashScr.splashScrStat >= 30)
		{
			g.setColor(0);
			g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
			GameCanvas.paintShukiren(GameCanvas.hw, GameCanvas.hh, g);
			ServerListScreen.paintDeleteData(g);
		}
	}

	// Token: 0x06000A36 RID: 2614 RVA: 0x000085AA File Offset: 0x000067AA
	public static void loadImg()
	{
		SplashScr.imgLogo = GameCanvas.loadImage("/gamelogo.png");
	}

	// Token: 0x040012F3 RID: 4851
	public static int splashScrStat;

	// Token: 0x040012F4 RID: 4852
	private bool isCheckConnect;

	// Token: 0x040012F5 RID: 4853
	private bool isSwitchToLogin;

	// Token: 0x040012F6 RID: 4854
	public static int nData = -1;

	// Token: 0x040012F7 RID: 4855
	public static int maxData = -1;

	// Token: 0x040012F8 RID: 4856
	public static SplashScr instance;

	// Token: 0x040012F9 RID: 4857
	public static Image imgLogo;

	// Token: 0x040012FA RID: 4858
	private int timeLoading = 10;

	// Token: 0x040012FB RID: 4859
	public long TIMEOUT;
}
