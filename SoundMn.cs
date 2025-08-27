using System;

// Token: 0x0200008A RID: 138
public class SoundMn
{
	// Token: 0x06000473 RID: 1139 RVA: 0x0000629E File Offset: 0x0000449E
	public static void init(SoundMn.AssetManager ac)
	{
		Sound.setActivity(ac);
	}

	// Token: 0x06000474 RID: 1140 RVA: 0x000062A6 File Offset: 0x000044A6
	public static SoundMn gI()
	{
		if (SoundMn.gIz == null)
		{
			SoundMn.gIz = new SoundMn();
		}
		return SoundMn.gIz;
	}

	// Token: 0x06000475 RID: 1141 RVA: 0x00029A34 File Offset: 0x00027C34
	public void loadSound(int mapID)
	{
		Sound.init(new int[]
		{
			SoundMn.AIR_SHIP,
			SoundMn.RAIN,
			SoundMn.TAITAONANGLUONG
		}, new int[]
		{
			SoundMn.GET_ITEM,
			SoundMn.MOVE,
			SoundMn.LOW_PUNCH,
			SoundMn.LOW_KICK,
			SoundMn.FLY,
			SoundMn.JUMP,
			SoundMn.PANEL_OPEN,
			SoundMn.BUTTON_CLOSE,
			SoundMn.BUTTON_CLICK,
			SoundMn.MEDIUM_PUNCH,
			SoundMn.MEDIUM_KICK,
			SoundMn.PANEL_OPEN,
			SoundMn.EAT_PEAN,
			SoundMn.OPEN_DIALOG,
			SoundMn.NORMAL_KAME,
			SoundMn.NAMEK_KAME,
			SoundMn.XAYDA_KAME,
			SoundMn.EXPLODE_1,
			SoundMn.EXPLODE_2,
			SoundMn.TRAIDAT_KAME,
			SoundMn.HP_UP,
			SoundMn.THAIDUONGHASAN,
			SoundMn.HOISINH,
			SoundMn.GONG,
			SoundMn.KHICHAY,
			SoundMn.BIG_EXPLODE,
			SoundMn.NAMEK_LAZER,
			SoundMn.NAMEK_CHARGE,
			SoundMn.RADAR_CLICK,
			SoundMn.RADAR_ITEM,
			SoundMn.FIREWORK,
			SoundMn.KAMEX10_0,
			SoundMn.KAMEX10_1,
			SoundMn.DESTROY_0,
			SoundMn.DESTROY_1,
			SoundMn.MAFUBA_0,
			SoundMn.MAFUBA_1,
			SoundMn.MAFUBA_2,
			SoundMn.DESTROY_2
		});
	}

	// Token: 0x06000476 RID: 1142 RVA: 0x00029BC4 File Offset: 0x00027DC4
	public void getSoundOption()
	{
		if (GameCanvas.loginScr.isLogin2 && global::Char.myCharz().taskMaint != null && global::Char.myCharz().taskMaint.taskId >= 2)
		{
			Panel.strTool = new string[]
			{
				mResources.radaCard,
				mResources.quayso,
				mResources.gameInfo,
				mResources.change_flag,
				mResources.change_zone,
				mResources.chat_world,
				mResources.account,
				mResources.option,
				mResources.change_account,
				mResources.REGISTOPROTECT
			};
			if (global::Char.myCharz().havePet)
			{
				Panel.strTool = new string[]
				{
					mResources.radaCard,
					mResources.quayso,
					mResources.gameInfo,
					mResources.pet,
					mResources.change_flag,
					mResources.change_zone,
					mResources.chat_world,
					mResources.account,
					mResources.option,
					mResources.change_account,
					mResources.REGISTOPROTECT
				};
			}
		}
		else
		{
			Panel.strTool = new string[]
			{
				mResources.radaCard,
				mResources.quayso,
				mResources.gameInfo,
				mResources.change_flag,
				mResources.change_zone,
				mResources.chat_world,
				mResources.account,
				mResources.option,
				mResources.change_account
			};
			if (global::Char.myCharz().havePet)
			{
				Panel.strTool = new string[]
				{
					mResources.radaCard,
					mResources.quayso,
					mResources.gameInfo,
					mResources.pet,
					mResources.change_flag,
					mResources.change_zone,
					mResources.chat_world,
					mResources.account,
					mResources.option,
					mResources.change_account
				};
			}
		}
		if (SoundMn.IsDelAcc)
		{
			string[] array = new string[Panel.strTool.Length + 1];
			for (int i = 0; i < Panel.strTool.Length; i++)
			{
				array[i] = Panel.strTool[i];
			}
			array[Panel.strTool.Length] = mResources.delacc;
			Panel.strTool = array;
		}
	}

	// Token: 0x06000477 RID: 1143 RVA: 0x00029DEC File Offset: 0x00027FEC
	public void getStrOption()
	{
		string text = "[x]   ";
		string text2 = "[  ]   ";
		if (Main.isPC)
		{
			Panel.strCauhinh = new string[]
			{
				(!global::Char.isPaintAura) ? (text2 + mResources.aura_off.Trim()) : (text + mResources.aura_off.Trim()),
				(!global::Char.isPaintAura2) ? (text2 + mResources.aura_off_2.Trim()) : (text + mResources.aura_off_2.Trim()),
				(!GameCanvas.isPlaySound) ? (text2 + mResources.turnOffSound) : (text + mResources.turnOffSound),
				(mGraphics.zoomLevel <= 1) ? (text2 + mResources.x2Screen) : (text + mResources.x1Screen)
			};
		}
		else
		{
			string text3 = ((GameScr.isAnalog != 0) ? (text + mResources.turnOffAnalog) : (text2 + mResources.turnOnAnalog));
			if (!GameCanvas.isTouch)
			{
				text3 = (GameScr.isPaintChatVip ? (text + mResources.serverchat_off) : (text2 + mResources.serverchat_off));
			}
			Panel.strCauhinh = new string[]
			{
				(!global::Char.isPaintAura) ? (text2 + mResources.aura_off.Trim()) : (text + mResources.aura_off.Trim()),
				(!global::Char.isPaintAura2) ? (text2 + mResources.aura_off_2.Trim()) : (text + mResources.aura_off_2.Trim()),
				(!GameCanvas.isPlaySound) ? (text2 + mResources.turnOffSound) : (text + mResources.turnOffSound),
				(!GameCanvas.lowGraphic) ? (text2 + mResources.cauhinhthap) : (text + mResources.cauhinhthap),
				text3
			};
		}
	}

	// Token: 0x06000478 RID: 1144 RVA: 0x000062C1 File Offset: 0x000044C1
	public void HP_MPup()
	{
		Sound.playSound(SoundMn.HP_UP, 0.5f);
	}

	// Token: 0x06000479 RID: 1145 RVA: 0x00029FF0 File Offset: 0x000281F0
	public void charPunch(bool isKick, float volumn)
	{
		if (!global::Char.myCharz().me)
		{
			SoundMn.volume /= 2f;
		}
		if (volumn <= 0f)
		{
			volumn = 0.01f;
		}
		int num = Res.random(0, 3);
		if (isKick)
		{
			Sound.playSound((num != 0) ? SoundMn.MEDIUM_KICK : SoundMn.LOW_KICK, 0.1f);
		}
		else
		{
			Sound.playSound((num != 0) ? SoundMn.MEDIUM_PUNCH : SoundMn.LOW_PUNCH, 0.1f);
		}
		this.poolCount++;
	}

	// Token: 0x0600047A RID: 1146 RVA: 0x000062D2 File Offset: 0x000044D2
	public void thaiduonghasan()
	{
		Sound.playSound(SoundMn.THAIDUONGHASAN, 0.5f);
		this.poolCount++;
	}

	// Token: 0x0600047B RID: 1147 RVA: 0x000062F1 File Offset: 0x000044F1
	public void rain()
	{
		Sound.playMus(SoundMn.RAIN, 0.3f, true);
	}

	// Token: 0x0600047C RID: 1148 RVA: 0x00006303 File Offset: 0x00004503
	public void gongName()
	{
		Sound.playSound(SoundMn.NAMEK_CHARGE, 0.3f);
		this.poolCount++;
	}

	// Token: 0x0600047D RID: 1149 RVA: 0x00006322 File Offset: 0x00004522
	public void gong()
	{
		Sound.playSound(SoundMn.GONG, 0.2f);
		this.poolCount++;
	}

	// Token: 0x0600047E RID: 1150 RVA: 0x00006341 File Offset: 0x00004541
	public void getItem()
	{
		Sound.playSound(SoundMn.GET_ITEM, 0.3f);
		this.poolCount++;
	}

	// Token: 0x0600047F RID: 1151 RVA: 0x0002A090 File Offset: 0x00028290
	public void soundToolOption()
	{
		GameCanvas.isPlaySound = !GameCanvas.isPlaySound;
		if (GameCanvas.isPlaySound)
		{
			SoundMn.gI().loadSound(TileMap.mapID);
			Rms.saveRMSInt("isPlaySound", 1);
		}
		else
		{
			SoundMn.gI().closeSound();
			Rms.saveRMSInt("isPlaySound", 0);
		}
		this.getStrOption();
	}

	// Token: 0x06000480 RID: 1152 RVA: 0x00006360 File Offset: 0x00004560
	public void chatVipToolOption()
	{
		GameScr.isPaintChatVip = !GameScr.isPaintChatVip;
		if (GameScr.isPaintChatVip)
		{
			Rms.saveRMSInt("serverchat", 0);
		}
		else
		{
			Rms.saveRMSInt("serverchat", 1);
		}
		this.getStrOption();
	}

	// Token: 0x06000481 RID: 1153 RVA: 0x0002A0F0 File Offset: 0x000282F0
	public void analogToolOption()
	{
		if (GameScr.isAnalog == 0)
		{
			GameScr.isAnalog = 1;
			Rms.saveRMSInt("analog", GameScr.isAnalog);
			GameScr.setSkillBarPosition();
		}
		else
		{
			GameScr.isAnalog = 0;
			Rms.saveRMSInt("analog", GameScr.isAnalog);
			GameScr.setSkillBarPosition();
		}
		this.getStrOption();
	}

	// Token: 0x06000482 RID: 1154 RVA: 0x0000639A File Offset: 0x0000459A
	public void CaseAnalog()
	{
		if (!Main.isPC)
		{
			if (!GameCanvas.isTouch)
			{
				this.chatVipToolOption();
			}
			else
			{
				this.analogToolOption();
			}
		}
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x0002A148 File Offset: 0x00028348
	public void CaseSizeScr()
	{
		if (GameCanvas.lowGraphic)
		{
			Rms.saveRMSInt("lowGraphic", 0);
			GameCanvas.startOK(mResources.plsRestartGame, 8885, null);
		}
		else
		{
			Rms.saveRMSInt("lowGraphic", 1);
			GameCanvas.startOK(mResources.plsRestartGame, 8885, null);
		}
		this.getStrOption();
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x000063C6 File Offset: 0x000045C6
	public void AuraToolOption()
	{
		if (global::Char.isPaintAura)
		{
			Rms.saveRMSInt("isPaintAura", 0);
			global::Char.isPaintAura = false;
		}
		else
		{
			Rms.saveRMSInt("isPaintAura", 1);
			global::Char.isPaintAura = true;
		}
		this.getStrOption();
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x000063FF File Offset: 0x000045FF
	public void AuraToolOption2()
	{
		if (global::Char.isPaintAura2)
		{
			Rms.saveRMSInt("isPaintAura2", 0);
			global::Char.isPaintAura2 = false;
		}
		else
		{
			Rms.saveRMSInt("isPaintAura2", 1);
			global::Char.isPaintAura2 = true;
		}
		this.getStrOption();
	}

	// Token: 0x06000486 RID: 1158 RVA: 0x00006438 File Offset: 0x00004638
	public void HatToolOption()
	{
		Service.gI().sendOptHat(0);
	}

	// Token: 0x06000487 RID: 1159 RVA: 0x00004229 File Offset: 0x00002429
	public void update()
	{
	}

	// Token: 0x06000488 RID: 1160 RVA: 0x00006445 File Offset: 0x00004645
	public void closeSound()
	{
		Sound.stopAll = true;
		this.stopAll();
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x00006453 File Offset: 0x00004653
	public void openSound()
	{
		if (Sound.music == null)
		{
			this.loadSound(0);
		}
		Sound.stopAll = false;
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x0000646C File Offset: 0x0000466C
	public void bigeExlode()
	{
		Sound.playSound(SoundMn.BIG_EXPLODE, 0.5f);
		this.poolCount++;
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x0000648B File Offset: 0x0000468B
	public void explode_1()
	{
		Sound.playSound(SoundMn.EXPLODE_1, 0.5f);
		this.poolCount++;
	}

	// Token: 0x0600048C RID: 1164 RVA: 0x0000648B File Offset: 0x0000468B
	public void explode_2()
	{
		Sound.playSound(SoundMn.EXPLODE_1, 0.5f);
		this.poolCount++;
	}

	// Token: 0x0600048D RID: 1165 RVA: 0x000064AA File Offset: 0x000046AA
	public void traidatKame()
	{
		Sound.playSound(SoundMn.TRAIDAT_KAME, 1f);
		this.poolCount++;
	}

	// Token: 0x0600048E RID: 1166 RVA: 0x000064C9 File Offset: 0x000046C9
	public void namekKame()
	{
		Sound.playSound(SoundMn.NAMEK_KAME, 0.3f);
		this.poolCount++;
	}

	// Token: 0x0600048F RID: 1167 RVA: 0x000064E8 File Offset: 0x000046E8
	public void nameLazer()
	{
		Sound.playSound(SoundMn.NAMEK_LAZER, 0.3f);
		this.poolCount++;
	}

	// Token: 0x06000490 RID: 1168 RVA: 0x00006507 File Offset: 0x00004707
	public void xaydaKame()
	{
		Sound.playSound(SoundMn.XAYDA_KAME, 0.3f);
		this.poolCount++;
	}

	// Token: 0x06000491 RID: 1169 RVA: 0x0002A1A0 File Offset: 0x000283A0
	public void mobKame(int type)
	{
		int num = SoundMn.XAYDA_KAME;
		if (type == 13)
		{
			num = SoundMn.NORMAL_KAME;
		}
		Sound.playSound(num, 0.1f);
		this.poolCount++;
	}

	// Token: 0x06000492 RID: 1170 RVA: 0x0002A1DC File Offset: 0x000283DC
	public void charRun(float volumn)
	{
		if (!global::Char.myCharz().me)
		{
			SoundMn.volume /= 2f;
			if (volumn <= 0f)
			{
				volumn = 0.01f;
			}
		}
		if (GameCanvas.gameTick % 8 == 0)
		{
			Sound.playSound(SoundMn.MOVE, volumn);
			this.poolCount++;
		}
	}

	// Token: 0x06000493 RID: 1171 RVA: 0x00006526 File Offset: 0x00004726
	public void monkeyRun(float volumn)
	{
		if (GameCanvas.gameTick % 8 == 0)
		{
			Sound.playSound(SoundMn.KHICHAY, 0.2f);
			this.poolCount++;
		}
	}

	// Token: 0x06000494 RID: 1172 RVA: 0x00006551 File Offset: 0x00004751
	public void charFall()
	{
		Sound.playSound(SoundMn.MOVE, 0.1f);
		this.poolCount++;
	}

	// Token: 0x06000495 RID: 1173 RVA: 0x00006570 File Offset: 0x00004770
	public void charJump()
	{
		Sound.playSound(SoundMn.MOVE, 0.2f);
		this.poolCount++;
	}

	// Token: 0x06000496 RID: 1174 RVA: 0x0000658F File Offset: 0x0000478F
	public void panelOpen()
	{
		Sound.playSound(SoundMn.PANEL_OPEN, 0.5f);
		this.poolCount++;
	}

	// Token: 0x06000497 RID: 1175 RVA: 0x000065AE File Offset: 0x000047AE
	public void buttonClose()
	{
		Sound.playSound(SoundMn.BUTTON_CLOSE, 0.5f);
		this.poolCount++;
	}

	// Token: 0x06000498 RID: 1176 RVA: 0x000065CD File Offset: 0x000047CD
	public void buttonClick()
	{
		Sound.playSound(SoundMn.BUTTON_CLICK, 0.5f);
		this.poolCount++;
	}

	// Token: 0x06000499 RID: 1177 RVA: 0x00004229 File Offset: 0x00002429
	public void stopMove()
	{
	}

	// Token: 0x0600049A RID: 1178 RVA: 0x000065EC File Offset: 0x000047EC
	public void charFly()
	{
		Sound.playSound(SoundMn.FLY, 0.2f);
		this.poolCount++;
	}

	// Token: 0x0600049B RID: 1179 RVA: 0x00004229 File Offset: 0x00002429
	public void stopFly()
	{
	}

	// Token: 0x0600049C RID: 1180 RVA: 0x000065AE File Offset: 0x000047AE
	public void openMenu()
	{
		Sound.playSound(SoundMn.BUTTON_CLOSE, 0.5f);
		this.poolCount++;
	}

	// Token: 0x0600049D RID: 1181 RVA: 0x0000660B File Offset: 0x0000480B
	public void panelClick()
	{
		Sound.playSound(SoundMn.PANEL_CLICK, 0.5f);
		this.poolCount++;
	}

	// Token: 0x0600049E RID: 1182 RVA: 0x0000662A File Offset: 0x0000482A
	public void eatPeans()
	{
		Sound.playSound(SoundMn.EAT_PEAN, 0.5f);
		this.poolCount++;
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x00006649 File Offset: 0x00004849
	public void openDialog()
	{
		Sound.playSound(SoundMn.OPEN_DIALOG, 0.5f);
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x0000665A File Offset: 0x0000485A
	public void hoisinh()
	{
		Sound.playSound(SoundMn.HOISINH, 0.5f);
		this.poolCount++;
	}

	// Token: 0x060004A1 RID: 1185 RVA: 0x00006679 File Offset: 0x00004879
	public void taitao()
	{
		Sound.playMus(SoundMn.TAITAONANGLUONG, 0.5f, true);
	}

	// Token: 0x060004A2 RID: 1186 RVA: 0x00004229 File Offset: 0x00002429
	public void taitaoPause()
	{
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x0002A240 File Offset: 0x00028440
	public bool isPlayRain()
	{
		bool flag;
		try
		{
			flag = Sound.isPlayingSound();
		}
		catch (Exception ex)
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x00003FBD File Offset: 0x000021BD
	public bool isPlayAirShip()
	{
		return false;
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x0000668B File Offset: 0x0000488B
	public void airShip()
	{
		SoundMn.cout++;
		if (SoundMn.cout % 2 == 0)
		{
			Sound.playMus(SoundMn.AIR_SHIP, 0.3f, false);
		}
	}

	// Token: 0x060004A6 RID: 1190 RVA: 0x00004229 File Offset: 0x00002429
	public void pauseAirShip()
	{
	}

	// Token: 0x060004A7 RID: 1191 RVA: 0x00004229 File Offset: 0x00002429
	public void resumeAirShip()
	{
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x000066B5 File Offset: 0x000048B5
	public void stopAll()
	{
		Sound.stopAllz();
	}

	// Token: 0x060004A9 RID: 1193 RVA: 0x000066BC File Offset: 0x000048BC
	public void backToRegister()
	{
		Session_ME.gI().close();
		GameCanvas.panel.hide();
		GameCanvas.loginScr.actRegister();
		GameCanvas.loginScr.switchToMe();
	}

	// Token: 0x060004AA RID: 1194 RVA: 0x000066E6 File Offset: 0x000048E6
	public void newKame()
	{
		this.poolCount++;
		if (this.poolCount % 15 == 0)
		{
			Sound.playSound(SoundMn.TRAIDAT_KAME, 0.5f);
		}
	}

	// Token: 0x060004AB RID: 1195 RVA: 0x00006713 File Offset: 0x00004913
	public void radarClick()
	{
		Sound.playSound(SoundMn.RADAR_CLICK, 0.5f);
	}

	// Token: 0x060004AC RID: 1196 RVA: 0x00006724 File Offset: 0x00004924
	public void radarItem()
	{
		Sound.playSound(SoundMn.RADAR_ITEM, 0.5f);
	}

	// Token: 0x060004AD RID: 1197 RVA: 0x00006735 File Offset: 0x00004935
	public static void playSound(int x, int y, int id, float volume)
	{
		Sound.playSound(id, volume);
	}

	// Token: 0x040007E2 RID: 2018
	public static bool IsDelAcc;

	// Token: 0x040007E3 RID: 2019
	public static SoundMn gIz;

	// Token: 0x040007E4 RID: 2020
	public static bool isSound = true;

	// Token: 0x040007E5 RID: 2021
	public static float volume = 0.5f;

	// Token: 0x040007E6 RID: 2022
	private static int MAX_VOLUME = 10;

	// Token: 0x040007E7 RID: 2023
	public static SoundMn.MediaPlayer[] music;

	// Token: 0x040007E8 RID: 2024
	public static SoundMn.SoundPool[] sound;

	// Token: 0x040007E9 RID: 2025
	public static int[] soundID;

	// Token: 0x040007EA RID: 2026
	public static int AIR_SHIP;

	// Token: 0x040007EB RID: 2027
	public static int RAIN = 1;

	// Token: 0x040007EC RID: 2028
	public static int TAITAONANGLUONG = 2;

	// Token: 0x040007ED RID: 2029
	public static int GET_ITEM;

	// Token: 0x040007EE RID: 2030
	public static int MOVE = 1;

	// Token: 0x040007EF RID: 2031
	public static int LOW_PUNCH = 2;

	// Token: 0x040007F0 RID: 2032
	public static int LOW_KICK = 3;

	// Token: 0x040007F1 RID: 2033
	public static int FLY = 4;

	// Token: 0x040007F2 RID: 2034
	public static int JUMP = 5;

	// Token: 0x040007F3 RID: 2035
	public static int PANEL_OPEN = 6;

	// Token: 0x040007F4 RID: 2036
	public static int BUTTON_CLOSE = 7;

	// Token: 0x040007F5 RID: 2037
	public static int BUTTON_CLICK = 8;

	// Token: 0x040007F6 RID: 2038
	public static int MEDIUM_PUNCH = 9;

	// Token: 0x040007F7 RID: 2039
	public static int MEDIUM_KICK = 10;

	// Token: 0x040007F8 RID: 2040
	public static int PANEL_CLICK = 11;

	// Token: 0x040007F9 RID: 2041
	public static int EAT_PEAN = 12;

	// Token: 0x040007FA RID: 2042
	public static int OPEN_DIALOG = 13;

	// Token: 0x040007FB RID: 2043
	public static int NORMAL_KAME = 14;

	// Token: 0x040007FC RID: 2044
	public static int NAMEK_KAME = 15;

	// Token: 0x040007FD RID: 2045
	public static int XAYDA_KAME = 16;

	// Token: 0x040007FE RID: 2046
	public static int EXPLODE_1 = 17;

	// Token: 0x040007FF RID: 2047
	public static int EXPLODE_2 = 18;

	// Token: 0x04000800 RID: 2048
	public static int TRAIDAT_KAME = 19;

	// Token: 0x04000801 RID: 2049
	public static int HP_UP = 20;

	// Token: 0x04000802 RID: 2050
	public static int THAIDUONGHASAN = 21;

	// Token: 0x04000803 RID: 2051
	public static int HOISINH = 22;

	// Token: 0x04000804 RID: 2052
	public static int GONG = 23;

	// Token: 0x04000805 RID: 2053
	public static int KHICHAY = 24;

	// Token: 0x04000806 RID: 2054
	public static int BIG_EXPLODE = 25;

	// Token: 0x04000807 RID: 2055
	public static int NAMEK_LAZER = 26;

	// Token: 0x04000808 RID: 2056
	public static int NAMEK_CHARGE = 27;

	// Token: 0x04000809 RID: 2057
	public static int RADAR_CLICK = 28;

	// Token: 0x0400080A RID: 2058
	public static int RADAR_ITEM = 29;

	// Token: 0x0400080B RID: 2059
	public static int FIREWORK = 30;

	// Token: 0x0400080C RID: 2060
	public static int KAMEX10_0 = 31;

	// Token: 0x0400080D RID: 2061
	public static int KAMEX10_1 = 32;

	// Token: 0x0400080E RID: 2062
	public static int DESTROY_0 = 33;

	// Token: 0x0400080F RID: 2063
	public static int DESTROY_1 = 34;

	// Token: 0x04000810 RID: 2064
	public static int MAFUBA_0 = 35;

	// Token: 0x04000811 RID: 2065
	public static int MAFUBA_1 = 36;

	// Token: 0x04000812 RID: 2066
	public static int MAFUBA_2 = 37;

	// Token: 0x04000813 RID: 2067
	public static int DESTROY_2 = 38;

	// Token: 0x04000814 RID: 2068
	public bool freePool;

	// Token: 0x04000815 RID: 2069
	public int poolCount;

	// Token: 0x04000816 RID: 2070
	public static int cout = 1;

	// Token: 0x0200008B RID: 139
	public class MediaPlayer
	{
	}

	// Token: 0x0200008C RID: 140
	public class SoundPool
	{
	}

	// Token: 0x0200008D RID: 141
	public class AssetManager
	{
	}
}
