using System;
using Assets.src.e;
using Assets.src.f;
using Assets.src.g;
using UnityEngine;

// Token: 0x02000099 RID: 153
public class Controller : IMessageHandler
{
	// Token: 0x060004CE RID: 1230 RVA: 0x00006827 File Offset: 0x00004A27
	public static Controller gI()
	{
		if (Controller.me == null)
		{
			Controller.me = new Controller();
		}
		return Controller.me;
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x00006842 File Offset: 0x00004A42
	public static Controller gI2()
	{
		if (Controller.me2 == null)
		{
			Controller.me2 = new Controller();
		}
		return Controller.me2;
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x0000685D File Offset: 0x00004A5D
	public void onConnectOK(bool isMain1)
	{
		Controller.isMain = isMain1;
		mSystem.onConnectOK();
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x0000686A File Offset: 0x00004A6A
	public void onConnectionFail(bool isMain1)
	{
		Controller.isMain = isMain1;
		mSystem.onConnectionFail();
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x00006877 File Offset: 0x00004A77
	public void onDisconnected(bool isMain1)
	{
		Controller.isMain = isMain1;
		mSystem.onDisconnected();
	}

	// Token: 0x060004D3 RID: 1235 RVA: 0x000310B8 File Offset: 0x0002F2B8
	public void requestItemPlayer(Message msg)
	{
		try
		{
			int num = (int)msg.reader().readUnsignedByte();
			Item item = GameScr.currentCharViewInfo.arrItemBody[num];
			item.saleCoinLock = msg.reader().readInt();
			item.sys = (int)msg.reader().readByte();
			item.options = new MyVector();
			try
			{
				for (;;)
				{
					ItemOption itemOption = this.readItemOption(msg);
					if (itemOption != null)
					{
						item.options.addElement(itemOption);
					}
				}
			}
			catch (Exception ex)
			{
				Cout.println("Loi tairequestItemPlayer 1" + ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			Cout.println("Loi tairequestItemPlayer 2" + ex2.ToString());
		}
	}

	// Token: 0x060004D4 RID: 1236 RVA: 0x00031184 File Offset: 0x0002F384
	public void onMessage(Message msg)
	{
		GameCanvas.debugSession.removeAllElements();
		GameCanvas.debug("SA1", 2);
		try
		{
			if ((int)msg.command != -74)
			{
				Res.outz("=========> [READ] cmd= " + msg.command);
			}
			global::Char @char = null;
			MyVector myVector = new MyVector();
			int i = 0;
			GameCanvas.timeLoading = 15;
			Controller2.readMessage(msg);
			sbyte command = msg.command;
			switch (command + 99)
			{
			case 0:
			{
				InfoDlg.hide();
				sbyte b = msg.reader().readByte();
				if ((int)b == 0)
				{
					GameCanvas.panel.vEnemy.removeAllElements();
					int num = (int)msg.reader().readUnsignedByte();
					for (int j = 0; j < num; j++)
					{
						global::Char char2 = new global::Char();
						char2.charID = msg.reader().readInt();
						char2.head = (int)msg.reader().readShort();
						char2.headICON = (int)msg.reader().readShort();
						char2.body = (int)msg.reader().readShort();
						char2.leg = (int)msg.reader().readShort();
						char2.bag = (int)msg.reader().readShort();
						char2.cName = msg.reader().readUTF();
						InfoItem infoItem = new InfoItem(msg.reader().readUTF());
						bool flag = msg.reader().readBoolean();
						infoItem.charInfo = char2;
						infoItem.isOnline = flag;
						Res.outz("isonline = " + flag);
						GameCanvas.panel.vEnemy.addElement(infoItem);
					}
					GameCanvas.panel.setTypeEnemy();
					GameCanvas.panel.show();
				}
				break;
			}
			case 1:
			{
				sbyte b2 = msg.reader().readByte();
				GameCanvas.menu.showMenu = false;
				if ((int)b2 == 0)
				{
					GameCanvas.startYesNoDlg(msg.reader().readUTF(), new Command(mResources.YES, GameCanvas.instance, 888397, msg.reader().readUTF()), new Command(mResources.NO, GameCanvas.instance, 888396, null));
				}
				break;
			}
			case 2:
				global::Char.myCharz().cNangdong = (long)msg.reader().readInt();
				break;
			case 3:
			{
				sbyte b3 = msg.reader().readByte();
				GameCanvas.panel.vTop.removeAllElements();
				string text = msg.reader().readUTF();
				sbyte b4 = msg.reader().readByte();
				for (int k = 0; k < (int)b4; k++)
				{
					int num2 = msg.reader().readInt();
					int num3 = msg.reader().readInt();
					short num4 = msg.reader().readShort();
					short num5 = msg.reader().readShort();
					short num6 = msg.reader().readShort();
					short num7 = msg.reader().readShort();
					string text2 = msg.reader().readUTF();
					string text3 = msg.reader().readUTF();
					TopInfo topInfo = new TopInfo();
					topInfo.rank = num2;
					topInfo.headID = (int)num4;
					topInfo.headICON = (int)num5;
					topInfo.body = num6;
					topInfo.leg = num7;
					topInfo.name = text2;
					topInfo.info = text3;
					topInfo.info2 = msg.reader().readUTF();
					topInfo.pId = num3;
					GameCanvas.panel.vTop.addElement(topInfo);
				}
				GameCanvas.panel.topName = text;
				GameCanvas.panel.setTypeTop(b3);
				GameCanvas.panel.show();
				break;
			}
			case 4:
			{
				sbyte b5 = msg.reader().readByte();
				Res.outz("type= " + b5);
				if ((int)b5 == 0)
				{
					int num8 = msg.reader().readInt();
					short num9 = msg.reader().readShort();
					long num10 = msg.reader().readLong();
					SoundMn.gI().explode_1();
					if (num8 == global::Char.myCharz().charID)
					{
						global::Char.myCharz().mobMe = new Mob(num8, false, false, false, false, false, (int)num9, 1, num10, 0, num10, (short)(global::Char.myCharz().cx + ((global::Char.myCharz().cdir != 1) ? (-40) : 40)), (short)global::Char.myCharz().cy, 4, 0);
						global::Char.myCharz().mobMe.isMobMe = true;
						EffecMn.addEff(new Effect(18, global::Char.myCharz().mobMe.x, global::Char.myCharz().mobMe.y, 2, 10, -1));
						global::Char.myCharz().tMobMeBorn = 30;
						GameScr.vMob.addElement(global::Char.myCharz().mobMe);
					}
					else
					{
						@char = GameScr.findCharInMap(num8);
						if (@char != null)
						{
							@char.mobMe = new Mob(num8, false, false, false, false, false, (int)num9, 1, num10, 0, num10, (short)@char.cx, (short)@char.cy, 4, 0)
							{
								isMobMe = true
							};
							GameScr.vMob.addElement(@char.mobMe);
						}
						else if (GameScr.findMobInMap(num8) == null)
						{
							Mob mob = new Mob(num8, false, false, false, false, false, (int)num9, 1, num10, 0, num10, -100, -100, 4, 0);
							mob.isMobMe = true;
							GameScr.vMob.addElement(mob);
						}
					}
				}
				if ((int)b5 == 1)
				{
					int num11 = msg.reader().readInt();
					int num12 = (int)msg.reader().readByte();
					Res.outz("mod attack id= " + num11);
					if (num11 == global::Char.myCharz().charID)
					{
						if (GameScr.findMobInMap(num12) != null)
						{
							global::Char.myCharz().mobMe.attackOtherMob(GameScr.findMobInMap(num12));
						}
					}
					else
					{
						@char = GameScr.findCharInMap(num11);
						if (@char != null && GameScr.findMobInMap(num12) != null)
						{
							@char.mobMe.attackOtherMob(GameScr.findMobInMap(num12));
						}
					}
				}
				if ((int)b5 == 2)
				{
					int num13 = msg.reader().readInt();
					int num14 = msg.reader().readInt();
					long num15 = msg.reader().readLong();
					long num16 = msg.reader().readLong();
					if (num13 == global::Char.myCharz().charID)
					{
						Res.outz("mob dame= " + num15);
						@char = GameScr.findCharInMap(num14);
						if (@char != null)
						{
							@char.cHPNew = num16;
							if (global::Char.myCharz().mobMe.isBusyAttackSomeOne)
							{
								@char.doInjure(num15, 0L, false, true);
							}
							else
							{
								global::Char.myCharz().mobMe.dame = num15;
								global::Char.myCharz().mobMe.setAttack(@char);
							}
						}
					}
					else
					{
						Mob mob2 = GameScr.findMobInMap(num13);
						if (mob2 != null)
						{
							if (num14 == global::Char.myCharz().charID)
							{
								global::Char.myCharz().cHPNew = num16;
								if (mob2.isBusyAttackSomeOne)
								{
									global::Char.myCharz().doInjure(num15, 0L, false, true);
								}
								else
								{
									mob2.dame = num15;
									mob2.setAttack(global::Char.myCharz());
								}
							}
							else
							{
								@char = GameScr.findCharInMap(num14);
								if (@char != null)
								{
									@char.cHPNew = num16;
									if (mob2.isBusyAttackSomeOne)
									{
										@char.doInjure(num15, 0L, false, true);
									}
									else
									{
										mob2.dame = num15;
										mob2.setAttack(@char);
									}
								}
							}
						}
					}
				}
				if ((int)b5 == 3)
				{
					int num17 = msg.reader().readInt();
					int num18 = msg.reader().readInt();
					long num19 = msg.reader().readLong();
					long num20 = msg.reader().readLong();
					@char = null;
					if (global::Char.myCharz().charID == num17)
					{
						@char = global::Char.myCharz();
					}
					else
					{
						@char = GameScr.findCharInMap(num17);
					}
					if (@char != null)
					{
						Mob mob2 = GameScr.findMobInMap(num18);
						if (@char.mobMe != null)
						{
							@char.mobMe.attackOtherMob(mob2);
						}
						if (mob2 != null)
						{
							mob2.hp = num19;
							mob2.updateHp_bar();
							if (num20 == 0L)
							{
								mob2.x = mob2.xFirst;
								mob2.y = mob2.yFirst;
								GameScr.startFlyText(mResources.miss, mob2.x, mob2.y - mob2.h, 0, -2, mFont.MISS);
							}
							else
							{
								GameScr.startFlyText("-" + num20, mob2.x, mob2.y - mob2.h, 0, -2, mFont.ORANGE);
							}
						}
					}
				}
				if ((int)b5 == 4)
				{
				}
				if ((int)b5 == 5)
				{
					int num21 = msg.reader().readInt();
					sbyte b6 = msg.reader().readByte();
					int num22 = msg.reader().readInt();
					long num23 = msg.reader().readLong();
					long num24 = msg.reader().readLong();
					@char = null;
					if (num21 == global::Char.myCharz().charID)
					{
						@char = global::Char.myCharz();
					}
					else
					{
						@char = GameScr.findCharInMap(num21);
					}
					if (@char == null)
					{
						return;
					}
					if ((TileMap.tileTypeAtPixel(@char.cx, @char.cy) & 2) == 2)
					{
						@char.setSkillPaint(GameScr.sks[(int)b6], 0);
					}
					else
					{
						@char.setSkillPaint(GameScr.sks[(int)b6], 1);
					}
					Mob mob3 = GameScr.findMobInMap(num22);
					if (@char.cx <= mob3.x)
					{
						@char.cdir = 1;
					}
					else
					{
						@char.cdir = -1;
					}
					@char.mobFocus = mob3;
					mob3.hp = num24;
					mob3.updateHp_bar();
					GameCanvas.debug("SA83v2", 2);
					if (num23 == 0L)
					{
						mob3.x = mob3.xFirst;
						mob3.y = mob3.yFirst;
						GameScr.startFlyText(mResources.miss, mob3.x, mob3.y - mob3.h, 0, -2, mFont.MISS);
					}
					else
					{
						GameScr.startFlyText("-" + num23, mob3.x, mob3.y - mob3.h, 0, -2, mFont.ORANGE);
					}
				}
				if ((int)b5 == 6)
				{
					int num25 = msg.reader().readInt();
					if (num25 == global::Char.myCharz().charID)
					{
						global::Char.myCharz().mobMe.startDie();
					}
					else
					{
						@char = GameScr.findCharInMap(num25);
						if (@char != null)
						{
							@char.mobMe.startDie();
						}
					}
				}
				if ((int)b5 == 7)
				{
					int num26 = msg.reader().readInt();
					if (num26 == global::Char.myCharz().charID)
					{
						global::Char.myCharz().mobMe = null;
						for (int l = 0; l < GameScr.vMob.size(); l++)
						{
							if (((Mob)GameScr.vMob.elementAt(l)).mobId == num26)
							{
								GameScr.vMob.removeElementAt(l);
							}
						}
					}
					else
					{
						@char = GameScr.findCharInMap(num26);
						for (int m = 0; m < GameScr.vMob.size(); m++)
						{
							if (((Mob)GameScr.vMob.elementAt(m)).mobId == num26)
							{
								GameScr.vMob.removeElementAt(m);
							}
						}
						if (@char != null)
						{
							@char.mobMe = null;
						}
					}
				}
				break;
			}
			case 5:
				while (msg.reader().available() > 0)
				{
					short num27 = msg.reader().readShort();
					int num28 = msg.reader().readInt();
					for (int n = 0; n < global::Char.myCharz().vSkill.size(); n++)
					{
						Skill skill = (Skill)global::Char.myCharz().vSkill.elementAt(n);
						if (skill != null && skill.skillId == num27)
						{
							if (num28 < skill.coolDown)
							{
								skill.lastTimeUseThisSkill = mSystem.currentTimeMillis() - (long)(skill.coolDown - num28);
							}
							Res.outz(string.Concat(new object[]
							{
								"1 chieu id= ",
								skill.template.id,
								" cooldown= ",
								num28,
								"curr cool down= ",
								skill.coolDown
							}));
						}
					}
				}
				break;
			case 6:
			{
				short num29 = msg.reader().readShort();
				BgItem.newSmallVersion = new sbyte[(int)num29];
				for (int num30 = 0; num30 < (int)num29; num30++)
				{
					BgItem.newSmallVersion[num30] = msg.reader().readByte();
				}
				break;
			}
			case 7:
				Main.typeClient = (int)msg.reader().readByte();
				if (Rms.loadRMSString("ResVersion") == null)
				{
					Rms.clearAll();
				}
				Rms.saveRMSInt("clienttype", Main.typeClient);
				Rms.saveRMSInt("lastZoomlevel", mGraphics.zoomLevel);
				if (Rms.loadRMSString("ResVersion") == null)
				{
					GameCanvas.startOK(mResources.plsRestartGame, 8885, null);
				}
				break;
			case 8:
			{
				sbyte b7 = msg.reader().readByte();
				GameCanvas.panel.mapNames = new string[(int)b7];
				GameCanvas.panel.planetNames = new string[(int)b7];
				for (int num31 = 0; num31 < (int)b7; num31++)
				{
					GameCanvas.panel.mapNames[num31] = msg.reader().readUTF();
					GameCanvas.panel.planetNames[num31] = msg.reader().readUTF();
				}
				GameCanvas.panel.setTypeMapTrans();
				GameCanvas.panel.show();
				break;
			}
			case 9:
			{
				sbyte b8 = msg.reader().readByte();
				int num32 = msg.reader().readInt();
				Res.outz("===> UPDATE_BODY:    type = " + b8);
				@char = ((global::Char.myCharz().charID != num32) ? GameScr.findCharInMap(num32) : global::Char.myCharz());
				if ((int)b8 != -1)
				{
					short num33 = msg.reader().readShort();
					short num34 = msg.reader().readShort();
					short num35 = msg.reader().readShort();
					sbyte b9 = msg.reader().readByte();
					if (@char != null)
					{
						if (@char.charID == num32)
						{
							@char.isMask = true;
							@char.isMonkey = b9;
							if ((int)@char.isMonkey != 0)
							{
								@char.isWaitMonkey = false;
								@char.isLockMove = false;
							}
						}
						else if (@char != null)
						{
							@char.isMask = true;
							@char.isMonkey = b9;
						}
						if (num33 != -1)
						{
							@char.head = (int)num33;
						}
						if (num34 != -1)
						{
							@char.body = (int)num34;
						}
						if (num35 != -1)
						{
							@char.leg = (int)num35;
						}
					}
				}
				if ((int)b8 == -1 && @char != null)
				{
					@char.isMask = false;
					@char.isMonkey = 0;
				}
				if (@char != null)
				{
					for (int num36 = 0; num36 < 54; num36++)
					{
						@char.removeEffChar(0, 201 + num36);
					}
					if (@char.bag >= 201 && @char.bag < 255)
					{
						@char.addEffChar(new Effect(@char.bag, @char, 2, -1, 10, 1)
						{
							typeEff = 5
						});
					}
					if (@char.bag == 30 && @char.me)
					{
						GameScr.isPickNgocRong = true;
					}
					if (@char.me)
					{
						GameScr.isudungCapsun4 = false;
						GameScr.isudungCapsun3 = false;
						for (int num37 = 0; num37 < global::Char.myCharz().arrItemBag.Length; num37++)
						{
							Item item = global::Char.myCharz().arrItemBag[num37];
							if (item != null)
							{
								if (item.template.id == 194)
								{
									GameScr.isudungCapsun4 = item.quantity > 0;
									if (GameScr.isudungCapsun4)
									{
										break;
									}
								}
								else if (item.template.id == 193)
								{
									GameScr.isudungCapsun3 = item.quantity > 0;
								}
							}
						}
					}
				}
				break;
			}
			default:
				if (command != -112)
				{
					if (command == -107)
					{
						sbyte b10 = msg.reader().readByte();
						if ((int)b10 == 0)
						{
							global::Char.myCharz().havePet = false;
						}
						if ((int)b10 == 1)
						{
							global::Char.myCharz().havePet = true;
						}
						if ((int)b10 == 2)
						{
							InfoDlg.hide();
							global::Char.myPetz().head = (int)msg.reader().readShort();
							global::Char.myPetz().setDefaultPart();
							int num38 = (int)msg.reader().readUnsignedByte();
							Res.outz("num body = " + num38);
							global::Char.myPetz().arrItemBody = new Item[num38];
							for (int num39 = 0; num39 < num38; num39++)
							{
								short num40 = msg.reader().readShort();
								Res.outz("template id= " + num40);
								if (num40 != -1)
								{
									Res.outz("1");
									global::Char.myPetz().arrItemBody[num39] = new Item();
									global::Char.myPetz().arrItemBody[num39].template = ItemTemplates.get(num40);
									int num41 = (int)global::Char.myPetz().arrItemBody[num39].template.type;
									global::Char.myPetz().arrItemBody[num39].quantity = msg.reader().readInt();
									Res.outz("3");
									global::Char.myPetz().arrItemBody[num39].info = msg.reader().readUTF();
									global::Char.myPetz().arrItemBody[num39].content = msg.reader().readUTF();
									int num42 = (int)msg.reader().readUnsignedByte();
									Res.outz("option size= " + num42);
									if (num42 != 0)
									{
										global::Char.myPetz().arrItemBody[num39].itemOption = new ItemOption[num42];
										for (int num43 = 0; num43 < global::Char.myPetz().arrItemBody[num39].itemOption.Length; num43++)
										{
											ItemOption itemOption = this.readItemOption(msg);
											if (itemOption != null)
											{
												global::Char.myPetz().arrItemBody[num39].itemOption[num43] = itemOption;
											}
										}
									}
									if (num41 == 0)
									{
										global::Char.myPetz().body = (int)global::Char.myPetz().arrItemBody[num39].template.part;
									}
									else if (num41 == 1)
									{
										global::Char.myPetz().leg = (int)global::Char.myPetz().arrItemBody[num39].template.part;
									}
								}
							}
							global::Char.myPetz().cHP = msg.reader().readLong();
							global::Char.myPetz().cHPFull = msg.reader().readLong();
							global::Char.myPetz().cMP = msg.reader().readLong();
							global::Char.myPetz().cMPFull = msg.reader().readLong();
							global::Char.myPetz().cDamFull = msg.reader().readLong();
							global::Char.myPetz().cName = msg.reader().readUTF();
							global::Char.myPetz().currStrLevel = msg.reader().readUTF();
							global::Char.myPetz().cPower = msg.reader().readLong();
							global::Char.myPetz().cTiemNang = msg.reader().readLong();
							global::Char.myPetz().petStatus = msg.reader().readByte();
							global::Char.myPetz().cStamina = (int)msg.reader().readShort();
							global::Char.myPetz().cMaxStamina = msg.reader().readShort();
							global::Char.myPetz().cCriticalFull = (int)msg.reader().readByte();
							global::Char.myPetz().cDefull = msg.reader().readLong();
							global::Char.myPetz().arrPetSkill = new Skill[(int)msg.reader().readByte()];
							Res.outz("SKILLENT = " + global::Char.myPetz().arrPetSkill);
							for (int num44 = 0; num44 < global::Char.myPetz().arrPetSkill.Length; num44++)
							{
								short num45 = msg.reader().readShort();
								if (num45 != -1)
								{
									global::Char.myPetz().arrPetSkill[num44] = Skills.get(num45);
								}
								else
								{
									global::Char.myPetz().arrPetSkill[num44] = new Skill();
									global::Char.myPetz().arrPetSkill[num44].template = null;
									global::Char.myPetz().arrPetSkill[num44].moreInfo = msg.reader().readUTF();
								}
							}
							if (GameCanvas.w > 2 * Panel.WIDTH_PANEL)
							{
								GameCanvas.panel2 = new Panel();
								GameCanvas.panel2.tabName[7] = new string[][] { new string[] { string.Empty } };
								GameCanvas.panel2.setTypeBodyOnly();
								GameCanvas.panel2.show();
								GameCanvas.panel.setTypePetMain();
								GameCanvas.panel.show();
							}
							else
							{
								GameCanvas.panel.tabName[21] = mResources.petMainTab;
								GameCanvas.panel.setTypePetMain();
								GameCanvas.panel.show();
							}
						}
					}
				}
				else
				{
					sbyte b11 = msg.reader().readByte();
					if ((int)b11 == 0)
					{
						sbyte b12 = msg.reader().readByte();
						GameScr.findMobInMap(b12).clearBody();
					}
					if ((int)b11 == 1)
					{
						sbyte b13 = msg.reader().readByte();
						GameScr.findMobInMap(b13).setBody(msg.reader().readShort());
					}
				}
				break;
			case 11:
				GameCanvas.endDlg();
				GameCanvas.serverScreen.switchToMe();
				break;
			case 12:
			{
				Res.outz("GET UPDATE_DATA " + msg.reader().available() + " bytes");
				msg.reader().mark(500000);
				this.createData(msg.reader(), true);
				msg.reader().reset();
				sbyte[] array = new sbyte[msg.reader().available()];
				msg.reader().readFully(ref array);
				sbyte[] array2 = new sbyte[] { GameScr.vcData };
				Rms.saveRMS("NRdataVersion", array2);
				LoginScr.isUpdateData = false;
				if ((int)GameScr.vsData == (int)GameScr.vcData && (int)GameScr.vsMap == (int)GameScr.vcMap && (int)GameScr.vsSkill == (int)GameScr.vcSkill && (int)GameScr.vsItem == (int)GameScr.vcItem)
				{
					Res.outz(string.Concat(new object[]
					{
						GameScr.vsData,
						",",
						GameScr.vsMap,
						",",
						GameScr.vsSkill,
						",",
						GameScr.vsItem
					}));
					GameScr.gI().readDart();
					GameScr.gI().readEfect();
					GameScr.gI().readArrow();
					GameScr.gI().readSkill();
					Service.gI().clientOk();
					return;
				}
				break;
			}
			case 13:
			{
				sbyte b14 = msg.reader().readByte();
				Res.outz("server gui ve giao dich action = " + b14);
				if ((int)b14 == 0)
				{
					int num46 = msg.reader().readInt();
					GameScr.gI().giaodich(num46);
				}
				if ((int)b14 == 1)
				{
					int num47 = msg.reader().readInt();
					global::Char char3 = GameScr.findCharInMap(num47);
					if (char3 == null)
					{
						return;
					}
					GameCanvas.panel.setTypeGiaoDich(char3);
					GameCanvas.panel.show();
					Service.gI().getPlayerMenu(num47);
				}
				if ((int)b14 == 2)
				{
					sbyte b15 = msg.reader().readByte();
					for (int num48 = 0; num48 < GameCanvas.panel.vMyGD.size(); num48++)
					{
						Item item2 = (Item)GameCanvas.panel.vMyGD.elementAt(num48);
						if (item2.indexUI == (int)b15)
						{
							GameCanvas.panel.vMyGD.removeElement(item2);
							break;
						}
					}
				}
				if ((int)b14 == 5)
				{
				}
				if ((int)b14 == 6)
				{
					GameCanvas.panel.isFriendLock = true;
					if (GameCanvas.panel2 != null)
					{
						GameCanvas.panel2.isFriendLock = true;
					}
					GameCanvas.panel.vFriendGD.removeAllElements();
					if (GameCanvas.panel2 != null)
					{
						GameCanvas.panel2.vFriendGD.removeAllElements();
					}
					int num49 = msg.reader().readInt();
					sbyte b16 = msg.reader().readByte();
					Res.outz("item size = " + b16);
					for (int num50 = 0; num50 < (int)b16; num50++)
					{
						Item item3 = new Item();
						item3.template = ItemTemplates.get(msg.reader().readShort());
						item3.quantity = msg.reader().readInt();
						int num51 = (int)msg.reader().readUnsignedByte();
						if (num51 != 0)
						{
							item3.itemOption = new ItemOption[num51];
							for (int num52 = 0; num52 < item3.itemOption.Length; num52++)
							{
								ItemOption itemOption2 = this.readItemOption(msg);
								if (itemOption2 != null)
								{
									item3.itemOption[num52] = itemOption2;
									item3.compare = GameCanvas.panel.getCompare(item3);
								}
							}
						}
						if (GameCanvas.panel2 != null)
						{
							GameCanvas.panel2.vFriendGD.addElement(item3);
						}
						else
						{
							GameCanvas.panel.vFriendGD.addElement(item3);
						}
					}
					if (GameCanvas.panel2 != null)
					{
						GameCanvas.panel2.setTabGiaoDich(false);
						GameCanvas.panel2.friendMoneyGD = num49;
					}
					else
					{
						GameCanvas.panel.friendMoneyGD = num49;
						if (GameCanvas.panel.currentTabIndex == 2)
						{
							GameCanvas.panel.setTabGiaoDich(false);
						}
					}
				}
				if ((int)b14 == 7)
				{
					InfoDlg.hide();
					if (GameCanvas.panel.isShow)
					{
						GameCanvas.panel.hide();
					}
				}
				break;
			}
			case 14:
			{
				Res.outz("CAP CHAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
				sbyte b17 = msg.reader().readByte();
				if ((int)b17 == 0)
				{
					int num53 = (int)msg.reader().readUnsignedShort();
					Res.outz("lent =" + num53);
					sbyte[] array3 = new sbyte[num53];
					msg.reader().read(ref array3, 0, num53);
					GameScr.imgCapcha = Image.createImage(array3, 0, num53);
					GameScr.gI().keyInput = "-----";
					GameScr.gI().strCapcha = msg.reader().readUTF();
					GameScr.gI().keyCapcha = new int[GameScr.gI().strCapcha.Length];
					GameScr.gI().mobCapcha = new Mob();
					GameScr.gI().right = null;
				}
				if ((int)b17 == 1)
				{
					MobCapcha.isAttack = true;
				}
				if ((int)b17 == 2)
				{
					MobCapcha.explode = true;
					GameScr.gI().right = GameScr.gI().cmdFocus;
				}
				break;
			}
			case 15:
			{
				int num54 = (int)msg.reader().readUnsignedByte();
				Mob mob4 = null;
				try
				{
					mob4 = (Mob)GameScr.vMob.elementAt(num54);
				}
				catch (Exception ex)
				{
				}
				if (mob4 != null)
				{
					mob4.maxHp = msg.reader().readLong();
				}
				break;
			}
			case 16:
			{
				sbyte b18 = msg.reader().readByte();
				if ((int)b18 == 0)
				{
					int num55 = (int)msg.reader().readShort();
					int num56 = (int)msg.reader().readShort();
					int num57 = (int)msg.reader().readUnsignedByte();
					int num58 = msg.reader().readInt();
					string text4 = msg.reader().readUTF();
					int num59 = (int)msg.reader().readShort();
					int num60 = (int)msg.reader().readShort();
					sbyte b19 = msg.reader().readByte();
					if ((int)b19 == 1)
					{
						GameScr.gI().isRongNamek = true;
					}
					else
					{
						GameScr.gI().isRongNamek = false;
					}
					GameScr.gI().xR = num59;
					GameScr.gI().yR = num60;
					Res.outz(string.Concat(new object[] { "xR= ", num59, " yR= ", num60, " +++++++++++++++++++++++++++++++++++++++" }));
					if (global::Char.myCharz().charID == num58)
					{
						GameCanvas.panel.hideNow();
						GameScr.gI().activeRongThanEff(true);
					}
					else if (TileMap.mapID == num55 && TileMap.zoneID == num57)
					{
						GameScr.gI().activeRongThanEff(false);
					}
					else if (mGraphics.zoomLevel > 1)
					{
						GameScr.gI().doiMauTroi();
					}
					GameScr.gI().mapRID = num55;
					GameScr.gI().bgRID = num56;
					GameScr.gI().zoneRID = num57;
				}
				if ((int)b18 == 1)
				{
					Res.outz(string.Concat(new object[]
					{
						"map RID = ",
						GameScr.gI().mapRID,
						" zone RID= ",
						GameScr.gI().zoneRID
					}));
					Res.outz(string.Concat(new object[]
					{
						"map ID = ",
						TileMap.mapID,
						" zone ID= ",
						TileMap.zoneID
					}));
					if (TileMap.mapID == GameScr.gI().mapRID && TileMap.zoneID == GameScr.gI().zoneRID)
					{
						GameScr.gI().hideRongThanEff();
					}
					else
					{
						GameScr.gI().isRongThanXuatHien = false;
						if (GameScr.gI().isRongNamek)
						{
							GameScr.gI().isRongNamek = false;
						}
					}
				}
				if ((int)b18 == 2)
				{
				}
				break;
			}
			case 17:
			{
				sbyte b20 = msg.reader().readByte();
				TileMap.tileIndex = new int[(int)b20][][];
				TileMap.tileType = new int[(int)b20][];
				for (int num61 = 0; num61 < (int)b20; num61++)
				{
					sbyte b21 = msg.reader().readByte();
					TileMap.tileType[num61] = new int[(int)b21];
					TileMap.tileIndex[num61] = new int[(int)b21][];
					for (int num62 = 0; num62 < (int)b21; num62++)
					{
						TileMap.tileType[num61][num62] = msg.reader().readInt();
						sbyte b22 = msg.reader().readByte();
						TileMap.tileIndex[num61][num62] = new int[(int)b22];
						for (int num63 = 0; num63 < (int)b22; num63++)
						{
							TileMap.tileIndex[num61][num62][num63] = (int)msg.reader().readByte();
						}
					}
				}
				break;
			}
			case 18:
			{
				sbyte b23 = msg.reader().readByte();
				if ((int)b23 == 0)
				{
					string text5 = msg.reader().readUTF();
					string text6 = msg.reader().readUTF();
					GameCanvas.panel.setTypeCombine();
					GameCanvas.panel.combineInfo = mFont.tahoma_7b_blue.splitFontArray(text5, Panel.WIDTH_PANEL);
					GameCanvas.panel.combineTopInfo = mFont.tahoma_7.splitFontArray(text6, Panel.WIDTH_PANEL);
					GameCanvas.panel.show();
				}
				if ((int)b23 == 1)
				{
					GameCanvas.panel.vItemCombine.removeAllElements();
					sbyte b24 = msg.reader().readByte();
					for (int num64 = 0; num64 < (int)b24; num64++)
					{
						sbyte b25 = msg.reader().readByte();
						for (int num65 = 0; num65 < global::Char.myCharz().arrItemBag.Length; num65++)
						{
							Item item4 = global::Char.myCharz().arrItemBag[num65];
							if (item4 != null && item4.indexUI == (int)b25)
							{
								item4.isSelect = true;
								GameCanvas.panel.vItemCombine.addElement(item4);
							}
						}
					}
					if (GameCanvas.panel.isShow)
					{
						GameCanvas.panel.setTabCombine();
					}
				}
				if ((int)b23 == 2)
				{
					GameCanvas.panel.combineSuccess = 0;
					GameCanvas.panel.setCombineEff(0);
				}
				if ((int)b23 == 3)
				{
					GameCanvas.panel.combineSuccess = 1;
					GameCanvas.panel.setCombineEff(0);
				}
				if ((int)b23 == 4)
				{
					short num66 = msg.reader().readShort();
					GameCanvas.panel.iconID3 = num66;
					GameCanvas.panel.combineSuccess = 0;
					GameCanvas.panel.setCombineEff(1);
				}
				if ((int)b23 == 5)
				{
					short num67 = msg.reader().readShort();
					GameCanvas.panel.iconID3 = num67;
					GameCanvas.panel.combineSuccess = 0;
					GameCanvas.panel.setCombineEff(2);
				}
				if ((int)b23 == 6)
				{
					short num68 = msg.reader().readShort();
					short num69 = msg.reader().readShort();
					GameCanvas.panel.combineSuccess = 0;
					GameCanvas.panel.setCombineEff(3);
					GameCanvas.panel.iconID1 = num68;
					GameCanvas.panel.iconID3 = num69;
				}
				if ((int)b23 == 7)
				{
					short num70 = msg.reader().readShort();
					GameCanvas.panel.iconID3 = num70;
					GameCanvas.panel.combineSuccess = 0;
					GameCanvas.panel.setCombineEff(4);
				}
				if ((int)b23 == 8)
				{
					GameCanvas.panel.iconID3 = -1;
					GameCanvas.panel.combineSuccess = 1;
					GameCanvas.panel.setCombineEff(4);
				}
				short num71 = 21;
				try
				{
					num71 = msg.reader().readShort();
					int num72 = (int)msg.reader().readShort();
					int num73 = (int)msg.reader().readShort();
					GameCanvas.panel.xS = num72 - GameScr.cmx;
					GameCanvas.panel.yS = num73 - GameScr.cmy;
				}
				catch (Exception ex2)
				{
				}
				for (int num74 = 0; num74 < GameScr.vNpc.size(); num74++)
				{
					Npc npc = (Npc)GameScr.vNpc.elementAt(num74);
					if (npc.template.npcTemplateId == (int)num71)
					{
						GameCanvas.panel.xS = npc.cx - GameScr.cmx;
						GameCanvas.panel.yS = npc.cy - GameScr.cmy;
						GameCanvas.panel.idNPC = (int)num71;
						break;
					}
				}
				break;
			}
			case 19:
			{
				sbyte b26 = msg.reader().readByte();
				InfoDlg.hide();
				if ((int)b26 == 0)
				{
					GameCanvas.panel.vFriend.removeAllElements();
					int num75 = (int)msg.reader().readUnsignedByte();
					for (int num76 = 0; num76 < num75; num76++)
					{
						global::Char char4 = new global::Char();
						char4.charID = msg.reader().readInt();
						char4.head = (int)msg.reader().readShort();
						char4.headICON = (int)msg.reader().readShort();
						char4.body = (int)msg.reader().readShort();
						char4.leg = (int)msg.reader().readShort();
						char4.bag = (int)msg.reader().readShort();
						char4.cName = msg.reader().readUTF();
						bool flag2 = msg.reader().readBoolean();
						InfoItem infoItem2 = new InfoItem(mResources.power + ": " + msg.reader().readUTF());
						infoItem2.charInfo = char4;
						infoItem2.isOnline = flag2;
						GameCanvas.panel.vFriend.addElement(infoItem2);
					}
					GameCanvas.panel.setTypeFriend();
					GameCanvas.panel.show();
				}
				if ((int)b26 == 3)
				{
					MyVector vFriend = GameCanvas.panel.vFriend;
					int num77 = msg.reader().readInt();
					Res.outz("online offline id=" + num77);
					for (int num78 = 0; num78 < vFriend.size(); num78++)
					{
						InfoItem infoItem3 = (InfoItem)vFriend.elementAt(num78);
						if (infoItem3.charInfo != null && infoItem3.charInfo.charID == num77)
						{
							Res.outz("online= " + infoItem3.isOnline);
							infoItem3.isOnline = msg.reader().readBoolean();
							break;
						}
					}
				}
				if ((int)b26 == 2)
				{
					MyVector vFriend2 = GameCanvas.panel.vFriend;
					int num79 = msg.reader().readInt();
					for (int num80 = 0; num80 < vFriend2.size(); num80++)
					{
						InfoItem infoItem4 = (InfoItem)vFriend2.elementAt(num80);
						if (infoItem4.charInfo != null && infoItem4.charInfo.charID == num79)
						{
							vFriend2.removeElement(infoItem4);
							break;
						}
					}
					if (GameCanvas.panel.isShow)
					{
						GameCanvas.panel.setTabFriend();
					}
				}
				break;
			}
			case 20:
			{
				InfoDlg.hide();
				int num81 = msg.reader().readInt();
				global::Char charMenu = GameCanvas.panel.charMenu;
				if (charMenu == null)
				{
					return;
				}
				charMenu.cPower = msg.reader().readLong();
				charMenu.currStrLevel = msg.reader().readUTF();
				break;
			}
			case 22:
			{
				short num82 = msg.reader().readShort();
				SmallImage.newSmallVersion = new sbyte[(int)num82];
				SmallImage.maxSmall = num82;
				SmallImage.imgNew = new Small[(int)num82];
				for (int num83 = 0; num83 < (int)num82; num83++)
				{
					SmallImage.newSmallVersion[num83] = msg.reader().readByte();
				}
				break;
			}
			case 23:
			{
				sbyte b27 = msg.reader().readByte();
				if ((int)b27 == 0)
				{
					sbyte b28 = msg.reader().readByte();
					if ((int)b28 <= 0)
					{
						return;
					}
					global::Char.myCharz().arrArchive = new Archivement[(int)b28];
					for (int num84 = 0; num84 < (int)b28; num84++)
					{
						global::Char.myCharz().arrArchive[num84] = new Archivement();
						global::Char.myCharz().arrArchive[num84].info1 = num84 + 1 + ". " + msg.reader().readUTF();
						global::Char.myCharz().arrArchive[num84].info2 = msg.reader().readUTF();
						global::Char.myCharz().arrArchive[num84].money = (int)msg.reader().readShort();
						global::Char.myCharz().arrArchive[num84].isFinish = msg.reader().readBoolean();
						global::Char.myCharz().arrArchive[num84].isRecieve = msg.reader().readBoolean();
					}
					GameCanvas.panel.setTypeArchivement();
					GameCanvas.panel.show();
				}
				else if ((int)b27 == 1)
				{
					int num85 = (int)msg.reader().readUnsignedByte();
					if (global::Char.myCharz().arrArchive[num85] != null)
					{
						global::Char.myCharz().arrArchive[num85].isRecieve = true;
					}
				}
				break;
			}
			case 25:
			{
				Res.outz("1>>GET_IMAGE_SOURCE = " + msg.reader().available());
				if (ServerListScreen.stopDownload)
				{
					return;
				}
				if (!GameCanvas.isGetResourceFromServer())
				{
					Service.gI().getResource(3, null);
					SmallImage.loadBigRMS();
					SplashScr.imgLogo = null;
					if (Rms.loadRMSString("acc") != null || Rms.loadRMSString("userAo" + ServerListScreen.ipSelect) != null)
					{
						LoginScr.isContinueToLogin = true;
					}
					GameCanvas.loginScr = new LoginScr();
					GameCanvas.loginScr.switchToMe();
					return;
				}
				bool flag3 = true;
				sbyte b29 = msg.reader().readByte();
				Res.outz("2>GET_IMAGE_SOURCE = " + b29);
				if ((int)b29 == 0)
				{
					int num86 = msg.reader().readInt();
					string text7 = Rms.loadRMSString("ResVersion");
					int num87 = ((text7 == null || !(text7 != string.Empty)) ? (-1) : int.Parse(text7));
					Res.outz(string.Concat(new object[] { ">>>GET_IMAGE_SOURCE: version>> ", text7, " <> ", num87, "!=", num86 }));
					if (num87 == -1 || num87 != num86)
					{
						GameCanvas.serverScreen.show2();
					}
					else
					{
						SmallImage.loadBigRMS();
						SplashScr.imgLogo = null;
						ServerListScreen.loadScreen = true;
						Res.outz(">>>vo ne: " + GameCanvas.currentScreen);
						if (GameCanvas.currentScreen != GameCanvas.loginScr)
						{
							if (GameCanvas.serverScreen == null)
							{
								GameCanvas.serverScreen = new ServerListScreen();
							}
							GameCanvas.serverScreen.switchToMe();
						}
						else
						{
							if (GameCanvas.loginScr == null)
							{
								GameCanvas.loginScr = new LoginScr();
							}
							GameCanvas.loginScr.doLogin();
						}
					}
				}
				if ((int)b29 == 1)
				{
					ServerListScreen.strWait = mResources.downloading_data;
					short num88 = msg.reader().readShort();
					ServerListScreen.nBig = (int)num88;
					Service.gI().getResource(2, null);
				}
				if ((int)b29 == 2)
				{
					try
					{
						Controller.isLoadingData = true;
						GameCanvas.endDlg();
						ServerListScreen.demPercent++;
						ServerListScreen.percent = ServerListScreen.demPercent * 100 / ServerListScreen.nBig;
						string text8 = msg.reader().readUTF();
						string[] array4 = Res.split(text8, "/", 0);
						string text9 = "x" + mGraphics.zoomLevel + array4[array4.Length - 1];
						int num89 = msg.reader().readInt();
						sbyte[] array5 = new sbyte[num89];
						msg.reader().read(ref array5, 0, num89);
						Rms.saveRMS(text9, array5);
					}
					catch (Exception ex3)
					{
						GameCanvas.startOK(mResources.pls_restart_game_error, 8885, null);
					}
				}
				if ((int)b29 == 3 && flag3)
				{
					Controller.isLoadingData = false;
					int num90 = msg.reader().readInt();
					Res.outz(">>>GET_IMAGE_SOURCE: lastVersion>> " + num90);
					Rms.saveRMSString("ResVersion", num90 + string.Empty);
					Service.gI().getResource(3, null);
					GameCanvas.endDlg();
					SplashScr.imgLogo = null;
					SmallImage.loadBigRMS();
					mSystem.gcc();
					ServerListScreen.bigOk = true;
					ServerListScreen.loadScreen = true;
					GameScr.gI().loadGameScr();
					GameScr.isLoadAllData = false;
					Service.gI().updateData();
					if (GameCanvas.currentScreen != GameCanvas.loginScr)
					{
						GameCanvas.serverScreen.switchToMe();
					}
				}
				break;
			}
			case 29:
			{
				Res.outz("BIG MESSAGE .......................................");
				GameCanvas.endDlg();
				int num91 = (int)msg.reader().readShort();
				string text10 = msg.reader().readUTF();
				ChatPopup.addBigMessage(text10, 100000, new Npc(-1, 0, 0, 0, 0, 0)
				{
					avatar = num91
				});
				sbyte b30 = msg.reader().readByte();
				if ((int)b30 == 0)
				{
					ChatPopup.serverChatPopUp.cmdMsg1 = new Command(mResources.CLOSE, ChatPopup.serverChatPopUp, 1001, null);
					ChatPopup.serverChatPopUp.cmdMsg1.x = GameCanvas.w / 2 - 35;
					ChatPopup.serverChatPopUp.cmdMsg1.y = GameCanvas.h - 35;
				}
				if ((int)b30 == 1)
				{
					string text11 = msg.reader().readUTF();
					string text12 = msg.reader().readUTF();
					ChatPopup.serverChatPopUp.cmdMsg1 = new Command(text12, ChatPopup.serverChatPopUp, 1000, text11);
					ChatPopup.serverChatPopUp.cmdMsg1.x = GameCanvas.w / 2 - 75;
					ChatPopup.serverChatPopUp.cmdMsg1.y = GameCanvas.h - 35;
					ChatPopup.serverChatPopUp.cmdMsg2 = new Command(mResources.CLOSE, ChatPopup.serverChatPopUp, 1001, null);
					ChatPopup.serverChatPopUp.cmdMsg2.x = GameCanvas.w / 2 + 11;
					ChatPopup.serverChatPopUp.cmdMsg2.y = GameCanvas.h - 35;
				}
				break;
			}
			case 30:
				global::Char.myCharz().cMaxStamina = msg.reader().readShort();
				break;
			case 31:
				global::Char.myCharz().cStamina = (int)msg.reader().readShort();
				break;
			case 32:
			{
				this.demCount += 1f;
				int num92 = msg.reader().readInt();
				Res.outz("RECIEVE  hinh small: " + num92);
				sbyte[] array6 = null;
				try
				{
					array6 = NinjaUtil.readByteArray(msg);
					Res.outz(">SIZE CHECK= " + array6.Length);
					if (num92 == 3896)
					{
					}
					SmallImage.imgNew[num92].img = this.createImage(array6);
				}
				catch (Exception ex4)
				{
					array6 = null;
					SmallImage.imgNew[num92].img = Image.createRGBImage(new int[1], 1, 1, true);
				}
				if (array6 != null && mGraphics.zoomLevel > 1)
				{
					Rms.saveRMS(mGraphics.zoomLevel + "Small" + num92, array6);
				}
				break;
			}
			case 33:
			{
				short num93 = msg.reader().readShort();
				sbyte[] array7 = NinjaUtil.readByteArray(msg);
				EffectData effDataById = Effect.getEffDataById((int)num93);
				sbyte b31 = msg.reader().readSByte();
				if ((int)b31 == 0)
				{
					effDataById.readData(array7);
				}
				else
				{
					effDataById.readDataNewBoss(array7, b31);
				}
				sbyte[] array8 = NinjaUtil.readByteArray(msg);
				effDataById.img = Image.createImage(array8, 0, array8.Length);
				break;
			}
			case 34:
			{
				InfoDlg.hide();
				int num94 = msg.reader().readInt();
				sbyte b32 = msg.reader().readByte();
				if ((int)b32 != 0)
				{
					if (global::Char.myCharz().charID == num94)
					{
						Controller.isStopReadMessage = true;
						GameScr.lockTick = 500;
						GameScr.gI().center = null;
						if ((int)b32 == 0 || (int)b32 == 1 || (int)b32 == 3)
						{
							Teleport teleport = new Teleport(global::Char.myCharz().cx, global::Char.myCharz().cy, global::Char.myCharz().head, global::Char.myCharz().cdir, 0, true, ((int)b32 != 1) ? ((int)b32) : global::Char.myCharz().cgender);
							Teleport.addTeleport(teleport);
						}
						if ((int)b32 == 2)
						{
							GameScr.lockTick = 50;
							global::Char.myCharz().hide();
						}
					}
					else
					{
						global::Char char5 = GameScr.findCharInMap(num94);
						if (((int)b32 == 0 || (int)b32 == 1 || (int)b32 == 3) && char5 != null)
						{
							char5.isUsePlane = true;
							Teleport.addTeleport(new Teleport(char5.cx, char5.cy, char5.head, char5.cdir, 0, false, ((int)b32 != 1) ? ((int)b32) : char5.cgender)
							{
								id = num94
							});
						}
						if ((int)b32 == 2)
						{
							char5.hide();
						}
					}
				}
				break;
			}
			case 35:
			{
				int num95 = msg.reader().readInt();
				int num96 = (int)msg.reader().readShort();
				@char = null;
				if (num95 == global::Char.myCharz().charID)
				{
					@char = global::Char.myCharz();
				}
				else
				{
					@char = GameScr.findCharInMap(num95);
				}
				if (@char == null)
				{
					return;
				}
				@char.bag = num96;
				for (int num97 = 0; num97 < 54; num97++)
				{
					@char.removeEffChar(0, 201 + num97);
				}
				if (@char.bag >= 201 && @char.bag < 255)
				{
					@char.addEffChar(new Effect(@char.bag, @char, 2, -1, 10, 1)
					{
						typeEff = 5
					});
				}
				Res.outz(string.Concat(new object[]
				{
					"cmd:-64 UPDATE BAG PLAER = ",
					(@char != null) ? @char.cName : string.Empty,
					num95,
					" BAG ID= ",
					num96
				}));
				if (num96 == 30 && @char.me)
				{
					GameScr.isPickNgocRong = true;
				}
				break;
			}
			case 36:
			{
				Res.outz("GET BAG");
				int num98 = (int)msg.reader().readShort();
				sbyte b33 = msg.reader().readByte();
				ClanImage clanImage = new ClanImage();
				clanImage.ID = num98;
				if ((int)b33 > 0)
				{
					clanImage.idImage = new short[(int)b33];
					for (int num99 = 0; num99 < (int)b33; num99++)
					{
						clanImage.idImage[num99] = msg.reader().readShort();
						Res.outz(string.Concat(new object[]
						{
							"ID=  ",
							num98,
							" frame= ",
							clanImage.idImage[num99]
						}));
					}
					ClanImage.idImages.put(num98 + string.Empty, clanImage);
				}
				break;
			}
			case 37:
			{
				int num100 = (int)msg.reader().readUnsignedByte();
				sbyte b34 = msg.reader().readByte();
				if ((int)b34 > 0)
				{
					ClanImage clanImage2 = ClanImage.getClanImage((short)num100);
					if (clanImage2 != null)
					{
						clanImage2.idImage = new short[(int)b34];
						for (int num101 = 0; num101 < (int)b34; num101++)
						{
							clanImage2.idImage[num101] = msg.reader().readShort();
							if (clanImage2.idImage[num101] > 0)
							{
								SmallImage.vKeys.addElement(clanImage2.idImage[num101] + string.Empty);
							}
						}
					}
				}
				break;
			}
			case 38:
			{
				int num102 = msg.reader().readInt();
				if (num102 != global::Char.myCharz().charID)
				{
					if (GameScr.findCharInMap(num102) != null)
					{
						GameScr.findCharInMap(num102).clanID = msg.reader().readInt();
						if (GameScr.findCharInMap(num102).clanID == -2)
						{
							GameScr.findCharInMap(num102).isCopy = true;
						}
					}
				}
				else if (global::Char.myCharz().clan != null)
				{
					global::Char.myCharz().clan.ID = msg.reader().readInt();
				}
				break;
			}
			case 39:
			{
				GameCanvas.debug("SA7666", 2);
				int num103 = msg.reader().readInt();
				int num104 = -1;
				if (num103 != global::Char.myCharz().charID)
				{
					global::Char char6 = GameScr.findCharInMap(num103);
					if (char6 == null)
					{
						return;
					}
					if (char6.currentMovePoint != null)
					{
						char6.createShadow(char6.cx, char6.cy, 10);
						char6.cx = char6.currentMovePoint.xEnd;
						char6.cy = char6.currentMovePoint.yEnd;
					}
					int num105 = (int)msg.reader().readUnsignedByte();
					if ((TileMap.tileTypeAtPixel(char6.cx, char6.cy) & 2) == 2)
					{
						char6.setSkillPaint(GameScr.sks[num105], 0);
					}
					else
					{
						char6.setSkillPaint(GameScr.sks[num105], 1);
					}
					sbyte b35 = msg.reader().readByte();
					global::Char[] array9 = new global::Char[(int)b35];
					for (i = 0; i < array9.Length; i++)
					{
						num104 = msg.reader().readInt();
						global::Char char7;
						if (num104 == global::Char.myCharz().charID)
						{
							char7 = global::Char.myCharz();
							if (!GameScr.isChangeZone && GameScr.isAutoPlay && GameScr.canAutoPlay)
							{
								Service.gI().requestChangeZone(-1, -1);
								GameScr.isChangeZone = true;
							}
						}
						else
						{
							char7 = GameScr.findCharInMap(num104);
						}
						array9[i] = char7;
						if (i == 0)
						{
							if (char6.cx <= char7.cx)
							{
								char6.cdir = 1;
							}
							else
							{
								char6.cdir = -1;
							}
						}
					}
					if (i > 0)
					{
						char6.attChars = new global::Char[i];
						for (i = 0; i < char6.attChars.Length; i++)
						{
							char6.attChars[i] = array9[i];
						}
						char6.mobFocus = null;
						char6.charFocus = char6.attChars[0];
					}
				}
				else
				{
					sbyte b36 = msg.reader().readByte();
					sbyte b37 = msg.reader().readByte();
					num104 = msg.reader().readInt();
				}
				try
				{
					sbyte b38 = msg.reader().readByte();
					Res.outz("isRead continue = " + b38);
					if ((int)b38 == 1)
					{
						sbyte b39 = msg.reader().readByte();
						Res.outz("type skill = " + b39);
						if (num104 == global::Char.myCharz().charID)
						{
							@char = global::Char.myCharz();
							long num106 = msg.reader().readLong();
							Res.outz("dame hit = " + num106);
							@char.isDie = msg.reader().readBoolean();
							if (@char.isDie)
							{
								global::Char.isLockKey = true;
							}
							Res.outz("isDie=" + @char.isDie + "---------------------------------------");
							int num107 = 0;
							bool flag4 = msg.reader().readBoolean();
							@char.isCrit = flag4;
							@char.isMob = false;
							num106 += (long)num107;
							@char.damHP = num106;
							if ((int)b39 == 0)
							{
								@char.doInjure(num106, 0L, flag4, false);
							}
						}
						else
						{
							@char = GameScr.findCharInMap(num104);
							if (@char == null)
							{
								return;
							}
							long num108 = msg.reader().readLong();
							Res.outz("dame hit= " + num108);
							@char.isDie = msg.reader().readBoolean();
							Res.outz("isDie=" + @char.isDie + "---------------------------------------");
							int num109 = 0;
							bool flag5 = msg.reader().readBoolean();
							@char.isCrit = flag5;
							@char.isMob = false;
							num108 += (long)num109;
							@char.damHP = num108;
							if ((int)b39 == 0)
							{
								@char.doInjure(num108, 0L, flag5, false);
							}
						}
					}
				}
				catch (Exception ex5)
				{
				}
				break;
			}
			case 40:
			{
				sbyte b40 = msg.reader().readByte();
				GameScr.gI().player_vs_player(msg.reader().readInt(), msg.reader().readInt(), msg.reader().readUTF(), b40);
				break;
			}
			case 41:
				break;
			case 42:
			{
				string text13 = msg.reader().readUTF();
				int num110 = msg.reader().readInt();
				int num111 = msg.reader().readInt();
				GameScr.gI().clanInvite(text13, num110, num111);
				break;
			}
			case 46:
			{
				InfoDlg.hide();
				bool flag6 = false;
				int num112 = msg.reader().readInt();
				Res.outz("clanId= " + num112);
				if (num112 == -1)
				{
					global::Char.myCharz().clan = null;
					ClanMessage.vMessage.removeAllElements();
					if (GameCanvas.panel.member != null)
					{
						GameCanvas.panel.member.removeAllElements();
					}
					if (GameCanvas.panel.myMember != null)
					{
						GameCanvas.panel.myMember.removeAllElements();
					}
					if (GameCanvas.currentScreen == GameScr.gI())
					{
						GameCanvas.panel.setTabClans();
					}
					return;
				}
				GameCanvas.panel.tabIcon = null;
				if (global::Char.myCharz().clan == null)
				{
					global::Char.myCharz().clan = new Clan();
				}
				global::Char.myCharz().clan.ID = num112;
				global::Char.myCharz().clan.name = msg.reader().readUTF();
				global::Char.myCharz().clan.slogan = msg.reader().readUTF();
				global::Char.myCharz().clan.imgID = (int)msg.reader().readShort();
				global::Char.myCharz().clan.powerPoint = msg.reader().readUTF();
				global::Char.myCharz().clan.leaderName = msg.reader().readUTF();
				global::Char.myCharz().clan.currMember = (int)msg.reader().readUnsignedByte();
				global::Char.myCharz().clan.maxMember = (int)msg.reader().readUnsignedByte();
				global::Char.myCharz().role = msg.reader().readByte();
				global::Char.myCharz().clan.clanPoint = msg.reader().readInt();
				global::Char.myCharz().clan.level = (int)msg.reader().readByte();
				GameCanvas.panel.myMember = new MyVector();
				for (int num113 = 0; num113 < global::Char.myCharz().clan.currMember; num113++)
				{
					Member member = new Member();
					member.ID = msg.reader().readInt();
					member.head = msg.reader().readShort();
					member.headICON = msg.reader().readShort();
					member.leg = msg.reader().readShort();
					member.body = msg.reader().readShort();
					member.name = msg.reader().readUTF();
					member.role = msg.reader().readByte();
					member.powerPoint = msg.reader().readUTF();
					member.donate = msg.reader().readInt();
					member.receive_donate = msg.reader().readInt();
					member.clanPoint = msg.reader().readInt();
					member.curClanPoint = msg.reader().readInt();
					member.joinTime = NinjaUtil.getDate(msg.reader().readInt());
					GameCanvas.panel.myMember.addElement(member);
				}
				int num114 = (int)msg.reader().readUnsignedByte();
				for (int num115 = 0; num115 < num114; num115++)
				{
					this.readClanMsg(msg, -1);
				}
				if (GameCanvas.panel.isSearchClan || GameCanvas.panel.isViewMember || GameCanvas.panel.isMessage)
				{
					GameCanvas.panel.setTabClans();
				}
				if (flag6)
				{
					GameCanvas.panel.setTabClans();
				}
				Res.outz("=>>>>>>>>>>>>>>>>>>>>>> -537 MY CLAN INFO");
				break;
			}
			case 47:
			{
				sbyte b41 = msg.reader().readByte();
				if ((int)b41 == 0)
				{
					Member member2 = new Member();
					member2.ID = msg.reader().readInt();
					member2.head = msg.reader().readShort();
					member2.headICON = msg.reader().readShort();
					member2.leg = msg.reader().readShort();
					member2.body = msg.reader().readShort();
					member2.name = msg.reader().readUTF();
					member2.role = msg.reader().readByte();
					member2.powerPoint = msg.reader().readUTF();
					member2.donate = msg.reader().readInt();
					member2.receive_donate = msg.reader().readInt();
					member2.clanPoint = msg.reader().readInt();
					member2.joinTime = NinjaUtil.getDate(msg.reader().readInt());
					if (GameCanvas.panel.myMember == null)
					{
						GameCanvas.panel.myMember = new MyVector();
					}
					GameCanvas.panel.myMember.addElement(member2);
					GameCanvas.panel.initTabClans();
				}
				if ((int)b41 == 1)
				{
					GameCanvas.panel.myMember.removeElementAt((int)msg.reader().readByte());
					GameCanvas.panel.currentListLength--;
					GameCanvas.panel.initTabClans();
				}
				if ((int)b41 == 2)
				{
					Member member3 = new Member();
					member3.ID = msg.reader().readInt();
					member3.head = msg.reader().readShort();
					member3.headICON = msg.reader().readShort();
					member3.leg = msg.reader().readShort();
					member3.body = msg.reader().readShort();
					member3.name = msg.reader().readUTF();
					member3.role = msg.reader().readByte();
					member3.powerPoint = msg.reader().readUTF();
					member3.donate = msg.reader().readInt();
					member3.receive_donate = msg.reader().readInt();
					member3.clanPoint = msg.reader().readInt();
					member3.joinTime = NinjaUtil.getDate(msg.reader().readInt());
					for (int num116 = 0; num116 < GameCanvas.panel.myMember.size(); num116++)
					{
						Member member4 = (Member)GameCanvas.panel.myMember.elementAt(num116);
						if (member4.ID == member3.ID)
						{
							if (global::Char.myCharz().charID == member3.ID)
							{
								global::Char.myCharz().role = member3.role;
							}
							Member member5 = member3;
							GameCanvas.panel.myMember.removeElement(member4);
							GameCanvas.panel.myMember.insertElementAt(member5, num116);
							return;
						}
					}
				}
				Res.outz("=>>>>>>>>>>>>>>>>>>>>>> -52  MY CLAN UPDSTE");
				break;
			}
			case 48:
				InfoDlg.hide();
				this.readClanMsg(msg, 0);
				if (GameCanvas.panel.isMessage && GameCanvas.panel.type == 5)
				{
					GameCanvas.panel.initTabClans();
				}
				break;
			case 49:
			{
				InfoDlg.hide();
				GameCanvas.panel.member = new MyVector();
				sbyte b42 = msg.reader().readByte();
				for (int num117 = 0; num117 < (int)b42; num117++)
				{
					Member member6 = new Member();
					member6.ID = msg.reader().readInt();
					member6.head = msg.reader().readShort();
					member6.headICON = msg.reader().readShort();
					member6.leg = msg.reader().readShort();
					member6.body = msg.reader().readShort();
					member6.name = msg.reader().readUTF();
					member6.role = msg.reader().readByte();
					member6.powerPoint = msg.reader().readUTF();
					member6.donate = msg.reader().readInt();
					member6.receive_donate = msg.reader().readInt();
					member6.clanPoint = msg.reader().readInt();
					member6.joinTime = NinjaUtil.getDate(msg.reader().readInt());
					GameCanvas.panel.member.addElement(member6);
				}
				GameCanvas.panel.isViewMember = true;
				GameCanvas.panel.isSearchClan = false;
				GameCanvas.panel.isMessage = false;
				GameCanvas.panel.currentListLength = GameCanvas.panel.member.size() + 2;
				GameCanvas.panel.initTabClans();
				break;
			}
			case 52:
			{
				InfoDlg.hide();
				sbyte b43 = msg.reader().readByte();
				Res.outz("clan = " + b43);
				if ((int)b43 == 0)
				{
					GameCanvas.panel.clanReport = mResources.cannot_find_clan;
					GameCanvas.panel.clans = null;
				}
				else
				{
					GameCanvas.panel.clans = new Clan[(int)b43];
					Res.outz("clan search lent= " + GameCanvas.panel.clans.Length);
					for (int num118 = 0; num118 < GameCanvas.panel.clans.Length; num118++)
					{
						GameCanvas.panel.clans[num118] = new Clan();
						GameCanvas.panel.clans[num118].ID = msg.reader().readInt();
						GameCanvas.panel.clans[num118].name = msg.reader().readUTF();
						GameCanvas.panel.clans[num118].slogan = msg.reader().readUTF();
						GameCanvas.panel.clans[num118].imgID = (int)msg.reader().readShort();
						GameCanvas.panel.clans[num118].powerPoint = msg.reader().readUTF();
						GameCanvas.panel.clans[num118].leaderName = msg.reader().readUTF();
						GameCanvas.panel.clans[num118].currMember = (int)msg.reader().readUnsignedByte();
						GameCanvas.panel.clans[num118].maxMember = (int)msg.reader().readUnsignedByte();
						GameCanvas.panel.clans[num118].date = msg.reader().readInt();
					}
				}
				GameCanvas.panel.isSearchClan = true;
				GameCanvas.panel.isViewMember = false;
				GameCanvas.panel.isMessage = false;
				if (GameCanvas.panel.isSearchClan)
				{
					GameCanvas.panel.initTabClans();
				}
				break;
			}
			case 53:
			{
				InfoDlg.hide();
				sbyte b44 = msg.reader().readByte();
				if ((int)b44 == 1 || (int)b44 == 3)
				{
					GameCanvas.endDlg();
					ClanImage.vClanImage.removeAllElements();
					int num119 = (int)msg.reader().readShort();
					for (int num120 = 0; num120 < num119; num120++)
					{
						ClanImage clanImage3 = new ClanImage();
						clanImage3.ID = (int)msg.reader().readShort();
						clanImage3.name = msg.reader().readUTF();
						clanImage3.xu = msg.reader().readInt();
						clanImage3.luong = msg.reader().readInt();
						if (!ClanImage.isExistClanImage(clanImage3.ID))
						{
							ClanImage.addClanImage(clanImage3);
						}
						else
						{
							ClanImage.getClanImage((short)clanImage3.ID).name = clanImage3.name;
							ClanImage.getClanImage((short)clanImage3.ID).xu = clanImage3.xu;
							ClanImage.getClanImage((short)clanImage3.ID).luong = clanImage3.luong;
						}
					}
					if (global::Char.myCharz().clan != null)
					{
						GameCanvas.panel.changeIcon();
					}
				}
				if ((int)b44 == 4)
				{
					global::Char.myCharz().clan.imgID = (int)msg.reader().readShort();
					global::Char.myCharz().clan.slogan = msg.reader().readUTF();
				}
				break;
			}
			case 54:
			{
				sbyte b45 = msg.reader().readByte();
				int num121 = msg.reader().readInt();
				short num122 = msg.reader().readShort();
				Res.outz(string.Concat(new object[] { ">.SKILL_NOT_FOCUS      skillNotFocusID: ", num122, " skill type= ", b45, "   player use= ", num121 }));
				if ((int)b45 == 20)
				{
					sbyte b46 = msg.reader().readByte();
					sbyte b47 = msg.reader().readByte();
					short num123 = msg.reader().readShort();
					bool flag7 = (int)msg.reader().readByte() != 0;
					sbyte b48 = msg.reader().readByte();
					sbyte b49 = -1;
					try
					{
						b49 = msg.reader().readByte();
					}
					catch (Exception ex6)
					{
					}
					Res.outz(">.SKILL_NOT_FOCUS  skill typeFrame= " + b46);
					if (global::Char.myCharz().charID == num121)
					{
						@char = global::Char.myCharz();
					}
					else
					{
						@char = GameScr.findCharInMap(num121);
					}
					@char.SetSkillPaint_NEW(num122, flag7, b46, b48, b47, num123, b49);
				}
				if ((int)b45 == 21)
				{
					Point point = new Point();
					point.x = (int)msg.reader().readShort();
					point.y = (int)msg.reader().readShort();
					short num124 = msg.reader().readShort();
					short num125 = msg.reader().readShort();
					sbyte b50 = 0;
					sbyte b51 = -1;
					Point[] array10 = null;
					if (global::Char.myCharz().charID == num121)
					{
						@char = global::Char.myCharz();
					}
					else
					{
						@char = GameScr.findCharInMap(num121);
					}
					try
					{
						b50 = msg.reader().readByte();
						sbyte b52 = msg.reader().readByte();
						if ((int)b52 > 0)
						{
							array10 = new Point[(int)b52];
							for (int num126 = 0; num126 < array10.Length; num126++)
							{
								array10[num126] = new Point();
								array10[num126].type = msg.reader().readByte();
								if ((int)array10[num126].type == 0)
								{
									array10[num126].id = (int)msg.reader().readByte();
								}
								else
								{
									array10[num126].id = msg.reader().readInt();
								}
							}
						}
					}
					catch (Exception ex7)
					{
					}
					try
					{
						b51 = msg.reader().readByte();
					}
					catch (Exception ex8)
					{
					}
					Res.outz(string.Concat(new object[] { ">.SKILL_NOT_FOCUS  skill targetDame= ", point.x, ":", point.y, "    c:", @char.cx, ":", @char.cy, "   cdir:", @char.cdir }));
					@char.SetSkillPaint_STT(1, num122, point, num124, num125, b50, array10, b51);
				}
				if ((int)b45 == 0)
				{
					Res.outz("id use= " + num121);
					if (global::Char.myCharz().charID != num121)
					{
						@char = GameScr.findCharInMap(num121);
						if ((TileMap.tileTypeAtPixel(@char.cx, @char.cy) & 2) == 2)
						{
							@char.setSkillPaint(GameScr.sks[(int)num122], 0);
						}
						else
						{
							@char.setSkillPaint(GameScr.sks[(int)num122], 1);
							@char.delayFall = 20;
						}
					}
					else
					{
						global::Char.myCharz().saveLoadPreviousSkill();
						Res.outz("LOAD LAST SKILL");
					}
					sbyte b53 = msg.reader().readByte();
					Res.outz("npc size= " + b53);
					for (int num127 = 0; num127 < (int)b53; num127++)
					{
						sbyte b54 = msg.reader().readByte();
						sbyte b55 = msg.reader().readByte();
						Res.outz("index= " + b54);
						if (num122 >= 42 && num122 <= 48)
						{
							((Mob)GameScr.vMob.elementAt((int)b54)).isFreez = true;
							((Mob)GameScr.vMob.elementAt((int)b54)).seconds = (int)b55;
							((Mob)GameScr.vMob.elementAt((int)b54)).last = (((Mob)GameScr.vMob.elementAt((int)b54)).cur = mSystem.currentTimeMillis());
						}
					}
					sbyte b56 = msg.reader().readByte();
					for (int num128 = 0; num128 < (int)b56; num128++)
					{
						int num129 = msg.reader().readInt();
						sbyte b57 = msg.reader().readByte();
						Res.outz(string.Concat(new object[]
						{
							"player ID= ",
							num129,
							" my ID= ",
							global::Char.myCharz().charID
						}));
						if (num122 >= 42 && num122 <= 48)
						{
							if (num129 == global::Char.myCharz().charID)
							{
								if (!global::Char.myCharz().isFlyAndCharge && !global::Char.myCharz().isStandAndCharge)
								{
									GameScr.gI().isFreez = true;
									global::Char.myCharz().isFreez = true;
									global::Char.myCharz().freezSeconds = (int)b57;
									global::Char.myCharz().lastFreez = (global::Char.myCharz().currFreez = mSystem.currentTimeMillis());
									global::Char.myCharz().isLockMove = true;
								}
							}
							else
							{
								@char = GameScr.findCharInMap(num129);
								if (@char != null && !@char.isFlyAndCharge && !@char.isStandAndCharge)
								{
									@char.isFreez = true;
									@char.seconds = (int)b57;
									@char.freezSeconds = (int)b57;
									@char.lastFreez = (GameScr.findCharInMap(num129).currFreez = mSystem.currentTimeMillis());
								}
							}
						}
					}
				}
				if ((int)b45 == 1)
				{
					if (num121 != global::Char.myCharz().charID)
					{
						try
						{
							GameScr.findCharInMap(num121).isCharge = true;
						}
						catch (Exception ex9)
						{
						}
					}
				}
				if ((int)b45 == 3)
				{
					if (num121 == global::Char.myCharz().charID)
					{
						global::Char.myCharz().isCharge = false;
						SoundMn.gI().taitaoPause();
						global::Char.myCharz().saveLoadPreviousSkill();
					}
					else
					{
						GameScr.findCharInMap(num121).isCharge = false;
					}
				}
				if ((int)b45 == 4)
				{
					if (num121 == global::Char.myCharz().charID)
					{
						global::Char.myCharz().seconds = (int)(msg.reader().readShort() - 1000);
						global::Char.myCharz().last = mSystem.currentTimeMillis();
						Res.outz(string.Concat(new object[]
						{
							"second= ",
							global::Char.myCharz().seconds,
							" last= ",
							global::Char.myCharz().last
						}));
					}
					else if (GameScr.findCharInMap(num121) != null)
					{
						global::Char char8 = GameScr.findCharInMap(num121);
						int cgender = char8.cgender;
						if (cgender == 0)
						{
							if (TileMap.mapID != 170)
							{
								@char.useChargeSkill(false);
							}
							else
							{
								if (num122 >= 77 && num122 <= 83)
								{
									@char.useChargeSkill(true);
								}
								if (num122 >= 70 && num122 <= 76)
								{
									@char.useChargeSkill(false);
								}
							}
						}
						else if (cgender == 1)
						{
							if (TileMap.mapID != 170)
							{
								@char.useChargeSkill(true);
							}
							else
							{
								bool flag8 = true;
								if (num122 >= 70 && num122 <= 76)
								{
									flag8 = false;
								}
								if (num122 >= 77 && num122 <= 83)
								{
									flag8 = true;
								}
								@char.useChargeSkill(flag8);
							}
						}
						else if (TileMap.mapID == 170)
						{
							bool flag9 = true;
							if (num122 >= 70 && num122 <= 76)
							{
								flag9 = false;
							}
							if (num122 >= 77 && num122 <= 83)
							{
								flag9 = true;
							}
							@char.useChargeSkill(flag9);
						}
						@char.skillTemplateId = (int)num122;
						if (num122 >= 70 && num122 <= 76)
						{
							@char.isUseSkillAfterCharge = true;
						}
						@char.seconds = (int)msg.reader().readShort();
						@char.last = mSystem.currentTimeMillis();
					}
				}
				if ((int)b45 == 5)
				{
					if (num121 == global::Char.myCharz().charID)
					{
						global::Char.myCharz().stopUseChargeSkill();
					}
					else if (GameScr.findCharInMap(num121) != null)
					{
						GameScr.findCharInMap(num121).stopUseChargeSkill();
					}
				}
				if ((int)b45 == 6)
				{
					if (num121 == global::Char.myCharz().charID)
					{
						global::Char.myCharz().setAutoSkillPaint(GameScr.sks[(int)num122], 0);
					}
					else if (GameScr.findCharInMap(num121) != null)
					{
						GameScr.findCharInMap(num121).setAutoSkillPaint(GameScr.sks[(int)num122], 0);
						SoundMn.gI().gong();
					}
				}
				if ((int)b45 == 7)
				{
					if (num121 == global::Char.myCharz().charID)
					{
						global::Char.myCharz().seconds = (int)msg.reader().readShort();
						Res.outz("second = " + global::Char.myCharz().seconds);
						global::Char.myCharz().last = mSystem.currentTimeMillis();
					}
					else if (GameScr.findCharInMap(num121) != null)
					{
						GameScr.findCharInMap(num121).useChargeSkill(true);
						GameScr.findCharInMap(num121).seconds = (int)msg.reader().readShort();
						GameScr.findCharInMap(num121).last = mSystem.currentTimeMillis();
						SoundMn.gI().gong();
					}
				}
				if ((int)b45 == 8)
				{
					if (num121 != global::Char.myCharz().charID)
					{
						if (GameScr.findCharInMap(num121) != null)
						{
							GameScr.findCharInMap(num121).setAutoSkillPaint(GameScr.sks[(int)num122], 0);
						}
					}
				}
				break;
			}
			case 55:
			{
				bool flag10 = false;
				if (GameCanvas.w > 2 * Panel.WIDTH_PANEL)
				{
					flag10 = true;
				}
				sbyte b58 = msg.reader().readByte();
				int num130 = (int)msg.reader().readUnsignedByte();
				global::Char.myCharz().arrItemShop = new Item[num130][];
				GameCanvas.panel.shopTabName = new string[num130 + (flag10 ? 0 : 1)][];
				for (int num131 = 0; num131 < GameCanvas.panel.shopTabName.Length; num131++)
				{
					GameCanvas.panel.shopTabName[num131] = new string[2];
				}
				if ((int)b58 == 2)
				{
					GameCanvas.panel.maxPageShop = new int[num130];
					GameCanvas.panel.currPageShop = new int[num130];
				}
				if (!flag10)
				{
					GameCanvas.panel.shopTabName[num130] = mResources.inventory;
				}
				for (int num132 = 0; num132 < num130; num132++)
				{
					string[] array11 = Res.split(msg.reader().readUTF(), "\n", 0);
					if ((int)b58 == 2)
					{
						GameCanvas.panel.maxPageShop[num132] = (int)msg.reader().readUnsignedByte();
					}
					if (array11.Length == 2)
					{
						GameCanvas.panel.shopTabName[num132] = array11;
					}
					if (array11.Length == 1)
					{
						GameCanvas.panel.shopTabName[num132][0] = array11[0];
						GameCanvas.panel.shopTabName[num132][1] = string.Empty;
					}
					int num133 = (int)msg.reader().readUnsignedByte();
					global::Char.myCharz().arrItemShop[num132] = new Item[num133];
					Panel.strWantToBuy = mResources.say_wat_do_u_want_to_buy;
					if ((int)b58 == 1)
					{
						Panel.strWantToBuy = mResources.say_wat_do_u_want_to_buy2;
					}
					for (int num134 = 0; num134 < num133; num134++)
					{
						short num135 = msg.reader().readShort();
						if (num135 != -1)
						{
							global::Char.myCharz().arrItemShop[num132][num134] = new Item();
							global::Char.myCharz().arrItemShop[num132][num134].template = ItemTemplates.get(num135);
							if ((int)b58 == 8)
							{
								global::Char.myCharz().arrItemShop[num132][num134].buyCoin = msg.reader().readInt();
								global::Char.myCharz().arrItemShop[num132][num134].buyGold = msg.reader().readInt();
								global::Char.myCharz().arrItemShop[num132][num134].quantity = msg.reader().readInt();
							}
							else if ((int)b58 == 4)
							{
								global::Char.myCharz().arrItemShop[num132][num134].reason = msg.reader().readUTF();
							}
							else if ((int)b58 == 0)
							{
								global::Char.myCharz().arrItemShop[num132][num134].buyCoin = msg.reader().readInt();
								global::Char.myCharz().arrItemShop[num132][num134].buyGold = msg.reader().readInt();
							}
							else if ((int)b58 == 1)
							{
								global::Char.myCharz().arrItemShop[num132][num134].powerRequire = msg.reader().readLong();
							}
							else if ((int)b58 == 2)
							{
								global::Char.myCharz().arrItemShop[num132][num134].itemId = (int)msg.reader().readShort();
								global::Char.myCharz().arrItemShop[num132][num134].buyCoin = msg.reader().readInt();
								global::Char.myCharz().arrItemShop[num132][num134].buyGold = msg.reader().readInt();
								global::Char.myCharz().arrItemShop[num132][num134].buyType = msg.reader().readByte();
								global::Char.myCharz().arrItemShop[num132][num134].quantity = msg.reader().readInt();
								global::Char.myCharz().arrItemShop[num132][num134].isMe = msg.reader().readByte();
							}
							else if ((int)b58 == 3)
							{
								global::Char.myCharz().arrItemShop[num132][num134].isBuySpec = true;
								global::Char.myCharz().arrItemShop[num132][num134].iconSpec = msg.reader().readShort();
								global::Char.myCharz().arrItemShop[num132][num134].buySpec = msg.reader().readInt();
							}
							int num136 = (int)msg.reader().readUnsignedByte();
							if (num136 != 0)
							{
								global::Char.myCharz().arrItemShop[num132][num134].itemOption = new ItemOption[num136];
								for (int num137 = 0; num137 < global::Char.myCharz().arrItemShop[num132][num134].itemOption.Length; num137++)
								{
									ItemOption itemOption3 = this.readItemOption(msg);
									if (itemOption3 != null)
									{
										global::Char.myCharz().arrItemShop[num132][num134].itemOption[num137] = itemOption3;
										global::Char.myCharz().arrItemShop[num132][num134].compare = GameCanvas.panel.getCompare(global::Char.myCharz().arrItemShop[num132][num134]);
									}
								}
							}
							sbyte b59 = msg.reader().readByte();
							global::Char.myCharz().arrItemShop[num132][num134].newItem = (int)b59 != 0;
							sbyte b60 = msg.reader().readByte();
							if ((int)b60 == 1)
							{
								int num138 = (int)msg.reader().readShort();
								int num139 = (int)msg.reader().readShort();
								int num140 = (int)msg.reader().readShort();
								int num141 = (int)msg.reader().readShort();
								global::Char.myCharz().arrItemShop[num132][num134].setPartTemp(num138, num139, num140, num141);
							}
							if ((int)b58 == 2 && GameMidlet.intVERSION >= 237)
							{
								global::Char.myCharz().arrItemShop[num132][num134].nameNguoiKyGui = msg.reader().readUTF();
								Res.err("nguoi ki gui  " + global::Char.myCharz().arrItemShop[num132][num134].nameNguoiKyGui);
							}
						}
					}
				}
				if (flag10)
				{
					if ((int)b58 != 2)
					{
						GameCanvas.panel2 = new Panel();
						GameCanvas.panel2.tabName[7] = new string[][] { new string[] { string.Empty } };
						GameCanvas.panel2.setTypeBodyOnly();
						GameCanvas.panel2.show();
					}
					else
					{
						GameCanvas.panel2 = new Panel();
						GameCanvas.panel2.setTypeKiGuiOnly();
						GameCanvas.panel2.show();
					}
				}
				GameCanvas.panel.tabName[1] = GameCanvas.panel.shopTabName;
				if ((int)b58 == 2)
				{
					string[][] array12 = GameCanvas.panel.tabName[1];
					if (flag10)
					{
						GameCanvas.panel.tabName[1] = new string[][]
						{
							array12[0],
							array12[1],
							array12[2],
							array12[3]
						};
					}
					else
					{
						GameCanvas.panel.tabName[1] = new string[][]
						{
							array12[0],
							array12[1],
							array12[2],
							array12[3],
							array12[4]
						};
					}
				}
				GameCanvas.panel.setTypeShop((int)b58);
				GameCanvas.panel.show();
				break;
			}
			case 56:
			{
				sbyte b61 = msg.reader().readByte();
				sbyte b62 = msg.reader().readByte();
				sbyte b63 = msg.reader().readByte();
				string text14 = msg.reader().readUTF();
				GameCanvas.panel.itemRequest(b61, text14, b62, b63);
				break;
			}
			case 57:
				global::Char.myCharz().cHPGoc = msg.readInt3Byte();
				global::Char.myCharz().cMPGoc = msg.readInt3Byte();
				global::Char.myCharz().cDamGoc = msg.reader().readInt();
				global::Char.myCharz().cHPFull = msg.reader().readLong();
				global::Char.myCharz().cMPFull = msg.reader().readLong();
				global::Char.myCharz().cHP = msg.reader().readLong();
				global::Char.myCharz().cMP = msg.reader().readLong();
				global::Char.myCharz().cspeed = (int)msg.reader().readByte();
				global::Char.myCharz().hpFrom1000TiemNang = msg.reader().readByte();
				global::Char.myCharz().mpFrom1000TiemNang = msg.reader().readByte();
				global::Char.myCharz().damFrom1000TiemNang = msg.reader().readByte();
				global::Char.myCharz().cDamFull = msg.reader().readLong();
				global::Char.myCharz().cDefull = msg.reader().readLong();
				global::Char.myCharz().cCriticalFull = (int)msg.reader().readByte();
				global::Char.myCharz().cTiemNang = msg.reader().readLong();
				global::Char.myCharz().expForOneAdd = msg.reader().readShort();
				global::Char.myCharz().cDefGoc = msg.reader().readInt();
				global::Char.myCharz().cCriticalGoc = (int)msg.reader().readByte();
				InfoDlg.hide();
				break;
			case 58:
			{
				sbyte b64 = msg.reader().readByte();
				global::Char.myCharz().strLevel = new string[(int)b64];
				for (int num142 = 0; num142 < (int)b64; num142++)
				{
					string text15 = msg.reader().readUTF();
					global::Char.myCharz().strLevel[num142] = text15;
				}
				Res.outz("---   xong  level caption cmd : " + msg.command);
				break;
			}
			case 62:
			{
				sbyte b65 = msg.reader().readByte();
				Res.outz("cAction= " + b65);
				if ((int)b65 == 0)
				{
					global::Char.myCharz().head = (int)msg.reader().readShort();
					global::Char.myCharz().setDefaultPart();
					int num143 = (int)msg.reader().readUnsignedByte();
					Res.outz("num body = " + num143);
					global::Char.myCharz().arrItemBody = new Item[num143];
					for (int num144 = 0; num144 < num143; num144++)
					{
						short num145 = msg.reader().readShort();
						if (num145 != -1)
						{
							global::Char.myCharz().arrItemBody[num144] = new Item();
							global::Char.myCharz().arrItemBody[num144].template = ItemTemplates.get(num145);
							int num146 = (int)global::Char.myCharz().arrItemBody[num144].template.type;
							global::Char.myCharz().arrItemBody[num144].quantity = msg.reader().readInt();
							global::Char.myCharz().arrItemBody[num144].info = msg.reader().readUTF();
							global::Char.myCharz().arrItemBody[num144].content = msg.reader().readUTF();
							int num147 = (int)msg.reader().readUnsignedByte();
							if (num147 != 0)
							{
								global::Char.myCharz().arrItemBody[num144].itemOption = new ItemOption[num147];
								for (int num148 = 0; num148 < global::Char.myCharz().arrItemBody[num144].itemOption.Length; num148++)
								{
									ItemOption itemOption4 = this.readItemOption(msg);
									if (itemOption4 != null)
									{
										global::Char.myCharz().arrItemBody[num144].itemOption[num148] = itemOption4;
									}
								}
							}
							if (num146 == 0)
							{
								global::Char.myCharz().body = (int)global::Char.myCharz().arrItemBody[num144].template.part;
							}
							else if (num146 == 1)
							{
								global::Char.myCharz().leg = (int)global::Char.myCharz().arrItemBody[num144].template.part;
							}
						}
					}
				}
				break;
			}
			case 63:
			{
				sbyte b66 = msg.reader().readByte();
				Res.outz("cAction= " + b66);
				GameScr.isudungCapsun4 = false;
				GameScr.isudungCapsun3 = false;
				if ((int)b66 == 0)
				{
					int num149 = (int)msg.reader().readUnsignedByte();
					global::Char.myCharz().arrItemBag = new Item[num149];
					GameScr.hpPotion = 0;
					Res.outz("numC=" + num149);
					for (int num150 = 0; num150 < num149; num150++)
					{
						short num151 = msg.reader().readShort();
						if (num151 != -1)
						{
							global::Char.myCharz().arrItemBag[num150] = new Item();
							global::Char.myCharz().arrItemBag[num150].template = ItemTemplates.get(num151);
							global::Char.myCharz().arrItemBag[num150].quantity = msg.reader().readInt();
							global::Char.myCharz().arrItemBag[num150].info = msg.reader().readUTF();
							global::Char.myCharz().arrItemBag[num150].content = msg.reader().readUTF();
							global::Char.myCharz().arrItemBag[num150].indexUI = num150;
							int num152 = (int)msg.reader().readUnsignedByte();
							if (num152 != 0)
							{
								global::Char.myCharz().arrItemBag[num150].itemOption = new ItemOption[num152];
								for (int num153 = 0; num153 < global::Char.myCharz().arrItemBag[num150].itemOption.Length; num153++)
								{
									ItemOption itemOption5 = this.readItemOption(msg);
									if (itemOption5 != null)
									{
										global::Char.myCharz().arrItemBag[num150].itemOption[num153] = itemOption5;
									}
								}
								global::Char.myCharz().arrItemBag[num150].compare = GameCanvas.panel.getCompare(global::Char.myCharz().arrItemBag[num150]);
							}
							if ((int)global::Char.myCharz().arrItemBag[num150].template.type == 11)
							{
							}
							if ((int)global::Char.myCharz().arrItemBag[num150].template.type == 6)
							{
								GameScr.hpPotion += global::Char.myCharz().arrItemBag[num150].quantity;
							}
							if (global::Char.myCharz().arrItemBag[num150].template.id == 194)
							{
								GameScr.isudungCapsun4 = global::Char.myCharz().arrItemBag[num150].quantity > 0;
							}
							else if (global::Char.myCharz().arrItemBag[num150].template.id == 193 && !GameScr.isudungCapsun4)
							{
								GameScr.isudungCapsun3 = global::Char.myCharz().arrItemBag[num150].quantity > 0;
							}
						}
					}
				}
				if ((int)b66 == 2)
				{
					sbyte b67 = msg.reader().readByte();
					int num154 = msg.reader().readInt();
					int quantity = global::Char.myCharz().arrItemBag[(int)b67].quantity;
					int id = (int)global::Char.myCharz().arrItemBag[(int)b67].template.id;
					global::Char.myCharz().arrItemBag[(int)b67].quantity = num154;
					if (global::Char.myCharz().arrItemBag[(int)b67].quantity < quantity && (int)global::Char.myCharz().arrItemBag[(int)b67].template.type == 6)
					{
						GameScr.hpPotion -= quantity - global::Char.myCharz().arrItemBag[(int)b67].quantity;
					}
					if (global::Char.myCharz().arrItemBag[(int)b67].quantity == 0)
					{
						global::Char.myCharz().arrItemBag[(int)b67] = null;
					}
					if (id == 194)
					{
						GameScr.isudungCapsun4 = num154 > 0;
					}
					else if (id == 193)
					{
						GameScr.isudungCapsun3 = num154 > 0;
					}
				}
				break;
			}
			case 64:
			{
				sbyte b68 = msg.reader().readByte();
				Res.outz("cAction= " + b68);
				if ((int)b68 == 0)
				{
					int num155 = (int)msg.reader().readUnsignedByte();
					global::Char.myCharz().arrItemBox = new Item[num155];
					GameCanvas.panel.hasUse = 0;
					for (int num156 = 0; num156 < num155; num156++)
					{
						short num157 = msg.reader().readShort();
						if (num157 != -1)
						{
							global::Char.myCharz().arrItemBox[num156] = new Item();
							global::Char.myCharz().arrItemBox[num156].template = ItemTemplates.get(num157);
							global::Char.myCharz().arrItemBox[num156].quantity = msg.reader().readInt();
							global::Char.myCharz().arrItemBox[num156].info = msg.reader().readUTF();
							global::Char.myCharz().arrItemBox[num156].content = msg.reader().readUTF();
							int num158 = (int)msg.reader().readUnsignedByte();
							if (num158 != 0)
							{
								global::Char.myCharz().arrItemBox[num156].itemOption = new ItemOption[num158];
								for (int num159 = 0; num159 < global::Char.myCharz().arrItemBox[num156].itemOption.Length; num159++)
								{
									ItemOption itemOption6 = this.readItemOption(msg);
									if (itemOption6 != null)
									{
										global::Char.myCharz().arrItemBox[num156].itemOption[num159] = itemOption6;
									}
								}
							}
							GameCanvas.panel.hasUse++;
						}
					}
				}
				if ((int)b68 == 1)
				{
					bool flag11 = false;
					try
					{
						sbyte b69 = msg.reader().readByte();
						if ((int)b69 == 1)
						{
							flag11 = true;
						}
					}
					catch (Exception ex10)
					{
					}
					GameCanvas.panel.setTypeBox();
					GameCanvas.panel.isBoxClan = flag11;
					GameCanvas.panel.show();
				}
				if ((int)b68 == 2)
				{
					sbyte b70 = msg.reader().readByte();
					int num160 = msg.reader().readInt();
					global::Char.myCharz().arrItemBox[(int)b70].quantity = num160;
					if (global::Char.myCharz().arrItemBox[(int)b70].quantity == 0)
					{
						global::Char.myCharz().arrItemBox[(int)b70] = null;
					}
				}
				break;
			}
			case 65:
			{
				sbyte b71 = msg.reader().readByte();
				Res.outz("act= " + b71);
				if ((int)b71 == 0 && GameScr.gI().magicTree != null)
				{
					Res.outz("toi duoc day");
					MagicTree magicTree = GameScr.gI().magicTree;
					magicTree.id = (int)msg.reader().readShort();
					magicTree.name = msg.reader().readUTF();
					magicTree.name = Res.changeString(magicTree.name);
					magicTree.x = (int)msg.reader().readShort();
					magicTree.y = (int)msg.reader().readShort();
					magicTree.level = (int)msg.reader().readByte();
					magicTree.currPeas = (int)msg.reader().readShort();
					magicTree.maxPeas = (int)msg.reader().readShort();
					Res.outz("curr Peas= " + magicTree.currPeas);
					magicTree.strInfo = msg.reader().readUTF();
					magicTree.seconds = msg.reader().readInt();
					magicTree.timeToRecieve = magicTree.seconds;
					sbyte b72 = msg.reader().readByte();
					magicTree.peaPostionX = new int[(int)b72];
					magicTree.peaPostionY = new int[(int)b72];
					for (int num161 = 0; num161 < (int)b72; num161++)
					{
						magicTree.peaPostionX[num161] = (int)msg.reader().readByte();
						magicTree.peaPostionY[num161] = (int)msg.reader().readByte();
					}
					magicTree.isUpdate = msg.reader().readBool();
					magicTree.last = (magicTree.cur = mSystem.currentTimeMillis());
					GameScr.gI().magicTree.isUpdateTree = true;
				}
				if ((int)b71 == 1)
				{
					myVector = new MyVector();
					try
					{
						while (msg.reader().available() > 0)
						{
							string text16 = msg.reader().readUTF();
							myVector.addElement(new Command(text16, GameCanvas.instance, 888392, null));
						}
					}
					catch (Exception ex11)
					{
						Cout.println("Loi MAGIC_TREE " + ex11.ToString());
					}
					GameCanvas.menu.startAt(myVector, 3);
				}
				if ((int)b71 == 2)
				{
					GameScr.gI().magicTree.remainPeas = (int)msg.reader().readShort();
					GameScr.gI().magicTree.seconds = msg.reader().readInt();
					GameScr.gI().magicTree.last = (GameScr.gI().magicTree.cur = mSystem.currentTimeMillis());
					GameScr.gI().magicTree.isUpdateTree = true;
					GameScr.gI().magicTree.isPeasEffect = true;
				}
				break;
			}
			case 67:
			{
				short num162 = msg.reader().readShort();
				int num163 = msg.reader().readInt();
				sbyte[] array13 = null;
				Image image = null;
				try
				{
					array13 = new sbyte[num163];
					for (int num164 = 0; num164 < num163; num164++)
					{
						array13[num164] = msg.reader().readByte();
					}
					image = Image.createImage(array13, 0, num163);
					BgItem.imgNew.put(num162 + string.Empty, image);
				}
				catch (Exception ex12)
				{
					array13 = null;
					BgItem.imgNew.put(num162 + string.Empty, Image.createRGBImage(new int[1], 1, 1, true));
				}
				if (array13 != null)
				{
					if (mGraphics.zoomLevel > 1)
					{
						Rms.saveRMS(mGraphics.zoomLevel + "bgItem" + num162, array13);
					}
					BgItemMn.blendcurrBg(num162, image);
				}
				break;
			}
			case 68:
			{
				TileMap.vItemBg.removeAllElements();
				short num165 = msg.reader().readShort();
				Res.err("[ITEM_BACKGROUND] nItem= " + num165);
				for (int num166 = 0; num166 < (int)num165; num166++)
				{
					BgItem bgItem = new BgItem();
					bgItem.id = num166;
					bgItem.idImage = msg.reader().readShort();
					bgItem.layer = msg.reader().readByte();
					bgItem.dx = (int)msg.reader().readShort();
					bgItem.dy = (int)msg.reader().readShort();
					sbyte b73 = msg.reader().readByte();
					bgItem.tileX = new int[(int)b73];
					bgItem.tileY = new int[(int)b73];
					for (int num167 = 0; num167 < (int)b73; num167++)
					{
						bgItem.tileX[num166] = (int)msg.reader().readByte();
						bgItem.tileY[num166] = (int)msg.reader().readByte();
					}
					TileMap.vItemBg.addElement(bgItem);
				}
				break;
			}
			case 69:
				this.messageSubCommand(msg);
				break;
			case 70:
				this.messageNotLogin(msg);
				break;
			case 71:
				this.messageNotMap(msg);
				break;
			case 73:
				ServerListScreen.testConnect = 2;
				GameCanvas.debug("SA2", 2);
				GameCanvas.startOKDlg(msg.reader().readUTF());
				InfoDlg.hide();
				LoginScr.isContinueToLogin = false;
				global::Char.isLoadingMap = false;
				if (GameCanvas.currentScreen == GameCanvas.loginScr)
				{
					GameCanvas.serverScreen.switchToMe();
				}
				break;
			case 74:
				GameCanvas.debug("SA3", 2);
				GameScr.info1.addInfo(msg.reader().readUTF(), 0);
				break;
			case 75:
				Res.outz("***************MAP_INFO**************");
				GameScr.isPickNgocRong = false;
				global::Char.isLoadingMap = true;
				Cout.println("GET MAP INFO");
				GameScr.gI().magicTree = null;
				GameCanvas.isLoading = true;
				GameCanvas.debug("SA75", 2);
				GameScr.resetAllvector();
				GameCanvas.endDlg();
				TileMap.vGo.removeAllElements();
				PopUp.vPopups.removeAllElements();
				mSystem.gcc();
				TileMap.mapID = (int)msg.reader().readUnsignedByte();
				TileMap.planetID = msg.reader().readByte();
				TileMap.tileID = (int)msg.reader().readByte();
				TileMap.bgID = (int)msg.reader().readByte();
				GameScr.isPaint_CT = TileMap.mapID != 170;
				Cout.println(string.Concat(new object[]
				{
					"load planet from server: ",
					TileMap.planetID,
					"bgType= ",
					TileMap.bgType,
					"............................."
				}));
				TileMap.typeMap = (int)msg.reader().readByte();
				TileMap.mapName = msg.reader().readUTF();
				TileMap.zoneID = (int)msg.reader().readByte();
				GameCanvas.debug("SA75x1", 2);
				try
				{
					TileMap.loadMapFromResource(TileMap.mapID);
				}
				catch (Exception ex13)
				{
					Service.gI().requestMaptemplate(TileMap.mapID);
					this.messWait = msg;
					break;
				}
				this.loadInfoMap(msg);
				try
				{
					sbyte b74 = msg.reader().readByte();
					TileMap.isMapDouble = (int)b74 != 0;
				}
				catch (Exception ex14)
				{
				}
				GameScr.cmx = GameScr.cmtoX;
				GameScr.cmy = GameScr.cmtoY;
				GameCanvas.isRequestMapID = 2;
				GameCanvas.waitingTimeChangeMap = mSystem.currentTimeMillis() + 1000L;
				break;
			case 77:
				GameCanvas.debug("SA65", 2);
				global::Char.isLockKey = true;
				global::Char.ischangingMap = true;
				GameScr.gI().timeStartMap = 0;
				GameScr.gI().timeLengthMap = 0;
				global::Char.myCharz().mobFocus = null;
				global::Char.myCharz().npcFocus = null;
				global::Char.myCharz().charFocus = null;
				global::Char.myCharz().itemFocus = null;
				global::Char.myCharz().focus.removeAllElements();
				global::Char.myCharz().testCharId = -9999;
				global::Char.myCharz().killCharId = -9999;
				GameCanvas.resetBg();
				GameScr.gI().resetButton();
				GameScr.gI().center = null;
				if (Effect.vEffData.size() > 15)
				{
					for (int num168 = 0; num168 < 5; num168++)
					{
						Effect.vEffData.removeElementAt(0);
					}
				}
				break;
			case 78:
			{
				GameCanvas.debug("SA60", 2);
				short num169 = msg.reader().readShort();
				for (int num170 = 0; num170 < GameScr.vItemMap.size(); num170++)
				{
					if (((ItemMap)GameScr.vItemMap.elementAt(num170)).itemMapID == (int)num169)
					{
						GameScr.vItemMap.removeElementAt(num170);
						break;
					}
				}
				break;
			}
			case 79:
			{
				GameCanvas.debug("SA61", 2);
				global::Char.myCharz().itemFocus = null;
				short num169 = msg.reader().readShort();
				for (int num171 = 0; num171 < GameScr.vItemMap.size(); num171++)
				{
					ItemMap itemMap = (ItemMap)GameScr.vItemMap.elementAt(num171);
					if (itemMap.itemMapID == (int)num169)
					{
						itemMap.setPoint(global::Char.myCharz().cx, global::Char.myCharz().cy - 10);
						string text17 = msg.reader().readUTF();
						i = 0;
						try
						{
							i = (int)msg.reader().readShort();
							if ((int)itemMap.template.type == 9)
							{
								i = (int)msg.reader().readShort();
								global::Char.myCharz().xu += (long)i;
								global::Char.myCharz().xuStr = Res.formatNumber(global::Char.myCharz().xu);
							}
							else if ((int)itemMap.template.type == 10)
							{
								i = (int)msg.reader().readShort();
								global::Char.myCharz().luong += i;
								global::Char.myCharz().luongStr = mSystem.numberTostring((long)global::Char.myCharz().luong);
							}
							else if ((int)itemMap.template.type == 34)
							{
								i = (int)msg.reader().readShort();
								global::Char.myCharz().luongKhoa += i;
								global::Char.myCharz().luongKhoaStr = mSystem.numberTostring((long)global::Char.myCharz().luongKhoa);
							}
						}
						catch (Exception ex15)
						{
						}
						if (text17.Equals(string.Empty))
						{
							if ((int)itemMap.template.type == 9)
							{
								GameScr.startFlyText(((i >= 0) ? "+" : string.Empty) + i, global::Char.myCharz().cx, global::Char.myCharz().cy - global::Char.myCharz().ch, 0, -2, mFont.YELLOW);
								SoundMn.gI().getItem();
							}
							else if ((int)itemMap.template.type == 10)
							{
								GameScr.startFlyText(((i >= 0) ? "+" : string.Empty) + i, global::Char.myCharz().cx, global::Char.myCharz().cy - global::Char.myCharz().ch, 0, -2, mFont.GREEN);
								SoundMn.gI().getItem();
							}
							else if ((int)itemMap.template.type == 34)
							{
								GameScr.startFlyText(((i >= 0) ? "+" : string.Empty) + i, global::Char.myCharz().cx, global::Char.myCharz().cy - global::Char.myCharz().ch, 0, -2, mFont.RED);
								SoundMn.gI().getItem();
							}
							else
							{
								GameScr.info1.addInfo(mResources.you_receive + " " + ((i <= 0) ? string.Empty : (i + " ")) + itemMap.template.name, 0);
								SoundMn.gI().getItem();
							}
							if (i > 0 && global::Char.myCharz().petFollow != null && global::Char.myCharz().petFollow.smallID == 4683)
							{
								ServerEffect.addServerEffect(55, global::Char.myCharz().petFollow.cmx, global::Char.myCharz().petFollow.cmy, 1);
								ServerEffect.addServerEffect(55, global::Char.myCharz().cx, global::Char.myCharz().cy, 1);
							}
						}
						else if (text17.Length == 1)
						{
							Cout.LogError3("strInf.Length =1:  " + text17);
						}
						else
						{
							GameScr.info1.addInfo(text17, 0);
						}
						break;
					}
				}
				break;
			}
			case 80:
			{
				GameCanvas.debug("SA62", 2);
				short num169 = msg.reader().readShort();
				@char = GameScr.findCharInMap(msg.reader().readInt());
				int num172 = 0;
				while (num172 < GameScr.vItemMap.size())
				{
					ItemMap itemMap2 = (ItemMap)GameScr.vItemMap.elementAt(num172);
					if (itemMap2.itemMapID == (int)num169)
					{
						if (@char == null)
						{
							return;
						}
						itemMap2.setPoint(@char.cx, @char.cy - 10);
						if (itemMap2.x < @char.cx)
						{
							@char.cdir = -1;
						}
						else if (itemMap2.x > @char.cx)
						{
							@char.cdir = 1;
						}
						break;
					}
					else
					{
						num172++;
					}
				}
				break;
			}
			case 81:
			{
				GameCanvas.debug("SA63", 2);
				int num173 = (int)msg.reader().readByte();
				GameScr.vItemMap.addElement(new ItemMap(msg.reader().readShort(), global::Char.myCharz().arrItemBag[num173].template.id, global::Char.myCharz().cx, global::Char.myCharz().cy, (int)msg.reader().readShort(), (int)msg.reader().readShort()));
				global::Char.myCharz().arrItemBag[num173] = null;
				break;
			}
			case 85:
				GameCanvas.debug("SA64", 2);
				@char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char == null)
				{
					return;
				}
				GameScr.vItemMap.addElement(new ItemMap(msg.reader().readShort(), msg.reader().readShort(), @char.cx, @char.cy, (int)msg.reader().readShort(), (int)msg.reader().readShort()));
				break;
			case 95:
			{
				GameCanvas.debug("SA76", 2);
				@char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char == null)
				{
					return;
				}
				GameCanvas.debug("SA76v1", 2);
				if ((TileMap.tileTypeAtPixel(@char.cx, @char.cy) & 2) == 2)
				{
					@char.setSkillPaint(GameScr.sks[(int)msg.reader().readUnsignedByte()], 0);
				}
				else
				{
					@char.setSkillPaint(GameScr.sks[(int)msg.reader().readUnsignedByte()], 1);
				}
				GameCanvas.debug("SA76v2", 2);
				@char.attMobs = new Mob[(int)msg.reader().readByte()];
				for (int num174 = 0; num174 < @char.attMobs.Length; num174++)
				{
					Mob mob5 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readByte());
					@char.attMobs[num174] = mob5;
					if (num174 == 0)
					{
						if (@char.cx <= mob5.x)
						{
							@char.cdir = 1;
						}
						else
						{
							@char.cdir = -1;
						}
					}
				}
				GameCanvas.debug("SA76v3", 2);
				@char.charFocus = null;
				@char.mobFocus = @char.attMobs[0];
				global::Char[] array9 = new global::Char[10];
				i = 0;
				try
				{
					for (i = 0; i < array9.Length; i++)
					{
						int num175 = msg.reader().readInt();
						global::Char char9;
						if (num175 == global::Char.myCharz().charID)
						{
							char9 = global::Char.myCharz();
						}
						else
						{
							char9 = GameScr.findCharInMap(num175);
						}
						array9[i] = char9;
						if (i == 0)
						{
							if (@char.cx <= char9.cx)
							{
								@char.cdir = 1;
							}
							else
							{
								@char.cdir = -1;
							}
						}
					}
				}
				catch (Exception ex16)
				{
					Cout.println("Loi PLAYER_ATTACK_N_P " + ex16.ToString());
				}
				GameCanvas.debug("SA76v4", 2);
				if (i > 0)
				{
					@char.attChars = new global::Char[i];
					for (i = 0; i < @char.attChars.Length; i++)
					{
						@char.attChars[i] = array9[i];
					}
					@char.charFocus = @char.attChars[0];
					@char.mobFocus = null;
				}
				GameCanvas.debug("SA76v5", 2);
				break;
			}
			case 99:
				this.readLogin(msg);
				break;
			case 100:
			{
				bool flag12 = msg.reader().readBool();
				Res.outz("isRes= " + flag12);
				if (!flag12)
				{
					GameCanvas.startOKDlg(msg.reader().readUTF());
				}
				else
				{
					GameCanvas.loginScr.isLogin2 = false;
					Rms.saveRMSString("userAo" + ServerListScreen.ipSelect, string.Empty);
					GameCanvas.endDlg();
					GameCanvas.loginScr.doLogin();
				}
				break;
			}
			case 101:
				global::Char.isLoadingMap = false;
				LoginScr.isLoggingIn = false;
				if (!GameScr.isLoadAllData)
				{
					GameScr.gI().initSelectChar();
				}
				BgItem.clearHashTable();
				GameCanvas.endDlg();
				CreateCharScr.isCreateChar = true;
				CreateCharScr.gI().switchToMe();
				break;
			case 105:
				GameCanvas.debug("SA70", 2);
				global::Char.myCharz().xu = msg.reader().readLong();
				global::Char.myCharz().luong = msg.reader().readInt();
				global::Char.myCharz().luongKhoa = msg.reader().readInt();
				global::Char.myCharz().xuStr = Res.formatNumber(global::Char.myCharz().xu);
				global::Char.myCharz().luongStr = mSystem.numberTostring((long)global::Char.myCharz().luong);
				global::Char.myCharz().luongKhoaStr = mSystem.numberTostring((long)global::Char.myCharz().luongKhoa);
				GameCanvas.endDlg();
				break;
			case 106:
			{
				sbyte b75 = msg.reader().readByte();
				short num176 = msg.reader().readShort();
				string text18 = msg.reader().readUTF();
				GameCanvas.panel.saleRequest(b75, text18, num176);
				break;
			}
			case 110:
			{
				GameCanvas.debug("SA9", 2);
				int num177 = (int)msg.reader().readShort();
				sbyte b76 = msg.reader().readByte();
				if ((int)b76 != 0)
				{
					Mob.arrMobTemplate[num177].data.readDataNewBoss(NinjaUtil.readByteArray(msg), b76);
				}
				else
				{
					Mob.arrMobTemplate[num177].data.readData(NinjaUtil.readByteArray(msg));
				}
				for (int num178 = 0; num178 < GameScr.vMob.size(); num178++)
				{
					Mob mob2 = (Mob)GameScr.vMob.elementAt(num178);
					if (mob2.templateId == num177)
					{
						mob2.w = Mob.arrMobTemplate[num177].data.width;
						mob2.h = Mob.arrMobTemplate[num177].data.height;
					}
				}
				sbyte[] array14 = NinjaUtil.readByteArray(msg);
				Image image2 = Image.createImage(array14, 0, array14.Length);
				Mob.arrMobTemplate[num177].data.img = image2;
				int num179 = (int)msg.reader().readByte();
				Mob.arrMobTemplate[num177].data.typeData = num179;
				if (num179 == 1 || num179 == 2)
				{
					this.readFrameBoss(msg, num177);
				}
				break;
			}
			case 111:
				this.read_cmdExtraBig(msg);
				break;
			case 119:
				this.phuban_Info(msg);
				break;
			case 123:
				this.read_cmdExtra(msg);
				break;
			case 126:
			{
				myVector = new MyVector();
				string text19 = msg.reader().readUTF();
				int num180 = (int)msg.reader().readByte();
				for (int num181 = 0; num181 < num180; num181++)
				{
					string text20 = msg.reader().readUTF();
					short num182 = msg.reader().readShort();
					myVector.addElement(new Command(text20, GameCanvas.instance, 88819, num182));
				}
				GameCanvas.menu.startWithoutCloseButton(myVector, 3);
				break;
			}
			case -128:
				GameCanvas.debug("SA58", 2);
				GameScr.gI().openUIZone(msg);
				break;
			case -125:
			{
				GameCanvas.debug("SA68", 2);
				int num183 = (int)msg.reader().readShort();
				for (int num184 = 0; num184 < GameScr.vNpc.size(); num184++)
				{
					Npc npc2 = (Npc)GameScr.vNpc.elementAt(num184);
					if (npc2.template.npcTemplateId == num183 && npc2.Equals(global::Char.myCharz().npcFocus))
					{
						string text21 = msg.reader().readUTF();
						string[] array15 = new string[(int)msg.reader().readByte()];
						for (int num185 = 0; num185 < array15.Length; num185++)
						{
							array15[num185] = msg.reader().readUTF();
						}
						GameScr.gI().createMenu(array15, npc2);
						ChatPopup.addChatPopup(text21, 100000, npc2);
						return;
					}
				}
				Npc npc3 = new Npc(num183, 0, -100, 100, num183, GameScr.info1.charId[global::Char.myCharz().cgender][2]);
				Res.outz((global::Char.myCharz().npcFocus == null) ? "null" : "!null");
				string text22 = msg.reader().readUTF();
				string[] array16 = new string[(int)msg.reader().readByte()];
				for (int num186 = 0; num186 < array16.Length; num186++)
				{
					array16[num186] = msg.reader().readUTF();
				}
				try
				{
					short num187 = msg.reader().readShort();
					npc3.avatar = (int)num187;
				}
				catch (Exception ex17)
				{
				}
				Res.outz((global::Char.myCharz().npcFocus == null) ? "null" : "!null");
				GameScr.gI().createMenu(array16, npc3);
				ChatPopup.addChatPopup(text22, 100000, npc3);
				break;
			}
			case -124:
			{
				GameCanvas.debug("SA51", 2);
				InfoDlg.hide();
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				myVector = new MyVector();
				try
				{
					for (;;)
					{
						string text23 = msg.reader().readUTF();
						myVector.addElement(new Command(text23, GameCanvas.instance, 88822, null));
					}
				}
				catch (Exception ex18)
				{
					Cout.println("Loi OPEN_UI_MENU " + ex18.ToString());
				}
				if (global::Char.myCharz().npcFocus == null)
				{
					return;
				}
				for (int num188 = 0; num188 < global::Char.myCharz().npcFocus.template.menu.Length; num188++)
				{
					string[] array17 = global::Char.myCharz().npcFocus.template.menu[num188];
					myVector.addElement(new Command(array17[0], GameCanvas.instance, 88820, array17));
				}
				GameCanvas.menu.startAt(myVector, 3);
				break;
			}
			case -119:
			{
				GameCanvas.debug("SA67", 2);
				InfoDlg.hide();
				int num183 = (int)msg.reader().readShort();
				Res.outz("OPEN_UI_SAY ID= " + num183);
				string text24 = msg.reader().readUTF();
				text24 = Res.changeString(text24);
				for (int num189 = 0; num189 < GameScr.vNpc.size(); num189++)
				{
					Npc npc4 = (Npc)GameScr.vNpc.elementAt(num189);
					Res.outz("npc id= " + npc4.template.npcTemplateId);
					if (npc4.template.npcTemplateId == num183)
					{
						ChatPopup.addChatPopupMultiLine(text24, 100000, npc4);
						GameCanvas.panel.hideNow();
						return;
					}
				}
				Npc npc5 = new Npc(num183, 0, 0, 0, num183, GameScr.info1.charId[global::Char.myCharz().cgender][2]);
				if (npc5.template.npcTemplateId == 5)
				{
					npc5.charID = 5;
				}
				try
				{
					npc5.avatar = (int)msg.reader().readShort();
				}
				catch (Exception ex19)
				{
				}
				ChatPopup.addChatPopupMultiLine(text24, 100000, npc5);
				GameCanvas.panel.hideNow();
				break;
			}
			case -118:
				GameCanvas.debug("SA49", 2);
				GameScr.gI().typeTradeOrder = 2;
				if (GameScr.gI().typeTrade >= 2 && GameScr.gI().typeTradeOrder >= 2)
				{
					InfoDlg.showWait();
				}
				break;
			case -117:
			{
				GameCanvas.debug("SA52", 2);
				GameCanvas.taskTick = 150;
				short num190 = msg.reader().readShort();
				sbyte b77 = msg.reader().readByte();
				string text25 = msg.reader().readUTF();
				text25 = Res.changeString(text25);
				string text26 = msg.reader().readUTF();
				text26 = Res.changeString(text26);
				string[] array18 = new string[(int)msg.reader().readByte()];
				string[] array19 = new string[array18.Length];
				GameScr.tasks = new int[array18.Length];
				GameScr.mapTasks = new int[array18.Length];
				short[] array20 = new short[array18.Length];
				short num191 = -1;
				for (int num192 = 0; num192 < array18.Length; num192++)
				{
					string text27 = msg.reader().readUTF();
					text27 = Res.changeString(text27);
					GameScr.tasks[num192] = (int)msg.reader().readByte();
					GameScr.mapTasks[num192] = (int)msg.reader().readShort();
					string text28 = msg.reader().readUTF();
					text28 = Res.changeString(text28);
					array20[num192] = -1;
					array18[num192] = text27;
					if (!text28.Equals(string.Empty))
					{
						array19[num192] = text28;
					}
				}
				try
				{
					num191 = msg.reader().readShort();
					Cout.println(" TASK_GET count:" + num191);
					for (int num193 = 0; num193 < array18.Length; num193++)
					{
						array20[num193] = msg.reader().readShort();
						Cout.println(num193 + " i TASK_GET   counts[i]:" + array20[num193]);
					}
				}
				catch (Exception ex20)
				{
					Cout.println("Loi TASK_GET " + ex20.ToString());
				}
				global::Char.myCharz().taskMaint = new Task(num190, b77, text25, text26, array18, array20, num191, array19);
				if (global::Char.myCharz().npcFocus != null)
				{
					Npc.clearEffTask();
				}
				global::Char.taskAction(true);
				break;
			}
			case -116:
				GameCanvas.debug("SA53", 2);
				GameCanvas.taskTick = 100;
				Res.outz("TASK NEXT");
				global::Char.myCharz().taskMaint.index++;
				global::Char.myCharz().taskMaint.count = 0;
				Npc.clearEffTask();
				global::Char.taskAction(true);
				break;
			case -114:
				GameCanvas.taskTick = 50;
				GameCanvas.debug("SA55", 2);
				global::Char.myCharz().taskMaint.count = msg.reader().readShort();
				if (global::Char.myCharz().npcFocus != null)
				{
					Npc.clearEffTask();
				}
				try
				{
					short num194 = msg.reader().readShort();
					short num195 = msg.reader().readShort();
					global::Char.myCharz().x_hint = num194;
					global::Char.myCharz().y_hint = num195;
				}
				catch (Exception ex21)
				{
				}
				break;
			case -111:
				GameCanvas.debug("SA5", 2);
				Cout.LogWarning("Controler RESET_POINT  " + global::Char.ischangingMap);
				global::Char.isLockKey = false;
				global::Char.myCharz().setResetPoint((int)msg.reader().readShort(), (int)msg.reader().readShort());
				break;
			case -110:
				GameCanvas.debug("SA4", 2);
				GameScr.gI().resetButton();
				break;
			case -107:
			{
				sbyte b78 = msg.reader().readByte();
				Panel.vGameInfo.removeAllElements();
				for (int num196 = 0; num196 < (int)b78; num196++)
				{
					GameInfo gameInfo = new GameInfo();
					gameInfo.id = msg.reader().readShort();
					gameInfo.main = msg.reader().readUTF();
					gameInfo.content = msg.reader().readUTF();
					Panel.vGameInfo.addElement(gameInfo);
					bool flag13 = Rms.loadRMSInt(gameInfo.id + string.Empty) != -1;
					gameInfo.hasRead = flag13;
				}
				break;
			}
			case -103:
			{
				@char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char == null)
				{
					return;
				}
				int num197 = (int)msg.reader().readUnsignedByte();
				if ((TileMap.tileTypeAtPixel(@char.cx, @char.cy) & 2) == 2)
				{
					@char.setSkillPaint(GameScr.sks[num197], 0);
				}
				else
				{
					@char.setSkillPaint(GameScr.sks[num197], 1);
				}
				Mob[] array21 = new Mob[10];
				i = 0;
				try
				{
					for (i = 0; i < array21.Length; i++)
					{
						Mob mob6 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readByte());
						array21[i] = mob6;
						if (i == 0)
						{
							if (@char.cx <= mob6.x)
							{
								@char.cdir = 1;
							}
							else
							{
								@char.cdir = -1;
							}
						}
					}
				}
				catch (Exception ex22)
				{
				}
				if (i > 0)
				{
					@char.attMobs = new Mob[i];
					for (i = 0; i < @char.attMobs.Length; i++)
					{
						@char.attMobs[i] = array21[i];
					}
					@char.charFocus = null;
					@char.mobFocus = @char.attMobs[0];
				}
				break;
			}
			case -101:
			{
				GameCanvas.debug("SXX6", 2);
				@char = null;
				int num175 = msg.reader().readInt();
				if (num175 == global::Char.myCharz().charID)
				{
					bool flag14 = false;
					@char = global::Char.myCharz();
					@char.cHP = msg.reader().readLong();
					long num198 = msg.reader().readLong();
					Res.outz("dame hit = " + num198);
					if (num198 != 0L)
					{
						@char.doInjure();
					}
					int num199 = 0;
					try
					{
						flag14 = msg.reader().readBoolean();
						sbyte b79 = msg.reader().readByte();
						if ((int)b79 != -1)
						{
							Res.outz("hit eff= " + b79);
							EffecMn.addEff(new Effect((int)b79, @char.cx, @char.cy, 3, 1, -1));
						}
					}
					catch (Exception ex23)
					{
					}
					num198 += (long)num199;
					if ((int)global::Char.myCharz().cTypePk != 4)
					{
						if (num198 == 0L)
						{
							GameScr.startFlyText(mResources.miss, @char.cx, @char.cy - @char.ch, 0, -3, mFont.MISS_ME);
						}
						else
						{
							GameScr.startFlyText("-" + num198, @char.cx, @char.cy - @char.ch, 0, -3, flag14 ? mFont.FATAL : mFont.RED);
						}
					}
				}
				else
				{
					@char = GameScr.findCharInMap(num175);
					if (@char == null)
					{
						return;
					}
					@char.cHP = msg.reader().readLong();
					bool flag15 = false;
					long num200 = msg.reader().readLong();
					if (num200 != 0L)
					{
						@char.doInjure();
					}
					int num201 = 0;
					try
					{
						flag15 = msg.reader().readBoolean();
						sbyte b80 = msg.reader().readByte();
						if ((int)b80 != -1)
						{
							Res.outz("hit eff= " + b80);
							EffecMn.addEff(new Effect((int)b80, @char.cx, @char.cy, 3, 1, -1));
						}
					}
					catch (Exception ex24)
					{
					}
					num200 += (long)num201;
					if ((int)@char.cTypePk != 4)
					{
						if (num200 == 0L)
						{
							GameScr.startFlyText(mResources.miss, @char.cx, @char.cy - @char.ch, 0, -3, mFont.MISS);
						}
						else
						{
							GameScr.startFlyText("-" + num200, @char.cx, @char.cy - @char.ch, 0, -3, flag15 ? mFont.FATAL : mFont.ORANGE);
						}
					}
				}
				break;
			}
			case -100:
			{
				GameCanvas.debug("SZ6", 2);
				MyVector myVector2 = new MyVector();
				myVector2.addElement(new Command(msg.reader().readUTF(), GameCanvas.instance, 88817, null));
				GameCanvas.menu.startAt(myVector2, 3);
				break;
			}
			case -99:
			{
				GameCanvas.debug("SZ7", 2);
				int num175 = msg.reader().readInt();
				global::Char char10;
				if (num175 == global::Char.myCharz().charID)
				{
					char10 = global::Char.myCharz();
				}
				else
				{
					char10 = GameScr.findCharInMap(num175);
				}
				char10.moveFast = new short[3];
				char10.moveFast[0] = 0;
				short num202 = msg.reader().readShort();
				short num203 = msg.reader().readShort();
				char10.moveFast[1] = num202;
				char10.moveFast[2] = num203;
				try
				{
					num175 = msg.reader().readInt();
					global::Char char11;
					if (num175 == global::Char.myCharz().charID)
					{
						char11 = global::Char.myCharz();
					}
					else
					{
						char11 = GameScr.findCharInMap(num175);
					}
					char11.cx = (int)num202;
					char11.cy = (int)num203;
				}
				catch (Exception ex25)
				{
					Cout.println("Loi MOVE_FAST " + ex25.ToString());
				}
				break;
			}
			case -95:
				GameCanvas.debug("SZ3", 2);
				@char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char != null)
				{
					@char.killCharId = global::Char.myCharz().charID;
					global::Char.myCharz().npcFocus = null;
					global::Char.myCharz().mobFocus = null;
					global::Char.myCharz().itemFocus = null;
					global::Char.myCharz().charFocus = @char;
					global::Char.isManualFocus = true;
					GameScr.info1.addInfo(@char.cName + mResources.CUU_SAT, 0);
				}
				break;
			case -94:
				GameCanvas.debug("SZ4", 2);
				global::Char.myCharz().killCharId = msg.reader().readInt();
				global::Char.myCharz().npcFocus = null;
				global::Char.myCharz().mobFocus = null;
				global::Char.myCharz().itemFocus = null;
				global::Char.myCharz().charFocus = GameScr.findCharInMap(global::Char.myCharz().killCharId);
				global::Char.isManualFocus = true;
				break;
			case -93:
				GameCanvas.debug("SZ5", 2);
				@char = global::Char.myCharz();
				try
				{
					@char = GameScr.findCharInMap(msg.reader().readInt());
				}
				catch (Exception ex26)
				{
					Cout.println("Loi CLEAR_CUU_SAT " + ex26.ToString());
				}
				@char.killCharId = -9999;
				break;
			case -92:
			{
				sbyte b81 = msg.reader().readSByte();
				string text29 = msg.reader().readUTF();
				short num204 = msg.reader().readShort();
				if (ItemTime.isExistMessage((int)b81))
				{
					if (num204 != 0)
					{
						ItemTime.getMessageById((int)b81).initTimeText(b81, text29, (int)num204);
					}
					else
					{
						GameScr.textTime.removeElement(ItemTime.getMessageById((int)b81));
					}
				}
				else
				{
					ItemTime itemTime = new ItemTime();
					itemTime.initTimeText(b81, text29, (int)num204);
					GameScr.textTime.addElement(itemTime);
				}
				break;
			}
			case -91:
				this.readGetImgByName(msg);
				break;
			case -89:
			{
				Res.outz("ADD ITEM TO MAP --------------------------------------");
				GameCanvas.debug("SA6333", 2);
				short num169 = msg.reader().readShort();
				short num205 = msg.reader().readShort();
				int num206 = (int)msg.reader().readShort();
				int num207 = (int)msg.reader().readShort();
				int num208 = msg.reader().readInt();
				short num209 = 0;
				if (num208 == -2)
				{
					num209 = msg.reader().readShort();
				}
				ItemMap itemMap3 = new ItemMap(num208, num169, num205, num206, num207, num209);
				bool flag16 = false;
				for (int num210 = 0; num210 < GameScr.vItemMap.size(); num210++)
				{
					ItemMap itemMap4 = (ItemMap)GameScr.vItemMap.elementAt(num210);
					if (itemMap4.itemMapID == itemMap3.itemMapID)
					{
						flag16 = true;
						break;
					}
				}
				if (!flag16)
				{
					GameScr.vItemMap.addElement(itemMap3);
				}
				break;
			}
			case -88:
				SoundMn.IsDelAcc = (int)msg.reader().readByte() != 0;
				break;
			case -79:
				break;
			case -78:
				break;
			case -76:
			{
				GameCanvas.debug("SXX4", 2);
				Mob mob7 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readUnsignedByte());
				mob7.isDisable = msg.reader().readBool();
				break;
			}
			case -75:
			{
				GameCanvas.debug("SXX5", 2);
				Mob mob7 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readUnsignedByte());
				mob7.isDontMove = msg.reader().readBool();
				break;
			}
			case -74:
			{
				GameCanvas.debug("SXX8", 2);
				int num175 = msg.reader().readInt();
				if (num175 == global::Char.myCharz().charID)
				{
					@char = global::Char.myCharz();
				}
				else
				{
					@char = GameScr.findCharInMap(num175);
				}
				if (@char == null)
				{
					return;
				}
				Mob mob8 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readUnsignedByte());
				if (@char.mobMe != null)
				{
					@char.mobMe.attackOtherMob(mob8);
				}
				break;
			}
			case -73:
			{
				int num175 = msg.reader().readInt();
				if (num175 == global::Char.myCharz().charID)
				{
					@char = global::Char.myCharz();
				}
				else
				{
					@char = GameScr.findCharInMap(num175);
					if (@char == null)
					{
						return;
					}
				}
				@char.cHP = @char.cHPFull;
				@char.cMP = @char.cMPFull;
				@char.cx = (int)msg.reader().readShort();
				@char.cy = (int)msg.reader().readShort();
				@char.liveFromDead();
				break;
			}
			case -72:
			{
				GameCanvas.debug("SXX5", 2);
				Mob mob7 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readUnsignedByte());
				mob7.isFire = msg.reader().readBool();
				break;
			}
			case -71:
			{
				GameCanvas.debug("SXX5", 2);
				Mob mob7 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readUnsignedByte());
				mob7.isIce = msg.reader().readBool();
				if (!mob7.isIce)
				{
					ServerEffect.addServerEffect(77, mob7.x, mob7.y - 9, 1);
				}
				break;
			}
			case -70:
			{
				GameCanvas.debug("SXX5", 2);
				Mob mob7 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readUnsignedByte());
				mob7.isWind = msg.reader().readBool();
				break;
			}
			case -69:
			{
				string text30 = msg.reader().readUTF();
				short num211 = msg.reader().readShort();
				GameCanvas.inputDlg.show(text30, new Command(mResources.ACCEPT, GameCanvas.instance, 88818, num211), TField.INPUT_TYPE_ANY);
				break;
			}
			case -67:
				GameCanvas.debug("SA577", 2);
				this.requestItemPlayer(msg);
				break;
			case -65:
			{
				if (GameCanvas.currentScreen == GameScr.instance)
				{
					GameCanvas.endDlg();
				}
				string text31 = msg.reader().readUTF();
				string text32 = msg.reader().readUTF();
				text32 = Res.changeString(text32);
				string text33 = string.Empty;
				global::Char char12 = null;
				sbyte b82 = 0;
				if (!text31.Equals(string.Empty))
				{
					char12 = new global::Char();
					char12.charID = msg.reader().readInt();
					char12.head = (int)msg.reader().readShort();
					char12.headICON = (int)msg.reader().readShort();
					char12.body = (int)msg.reader().readShort();
					char12.bag = (int)msg.reader().readShort();
					char12.leg = (int)msg.reader().readShort();
					b82 = msg.reader().readByte();
					char12.cName = text31;
				}
				text33 += text32;
				InfoDlg.hide();
				if (text31.Equals(string.Empty))
				{
					GameScr.info1.addInfo(text33, 0);
				}
				else
				{
					GameScr.info2.addInfoWithChar(text33, char12, (int)b82 == 0);
					if (GameCanvas.panel.isShow && GameCanvas.panel.type == 8)
					{
						GameCanvas.panel.initLogMessage();
					}
				}
				break;
			}
			case -63:
				GameCanvas.debug("SA3", 2);
				GameScr.info1.addInfo(msg.reader().readUTF(), 0);
				break;
			case -45:
			{
				sbyte b83 = msg.reader().readByte();
				Res.outz("spec type= " + b83);
				if ((int)b83 == 0)
				{
					Panel.spearcialImage = msg.reader().readShort();
					Panel.specialInfo = msg.reader().readUTF();
				}
				else if ((int)b83 == 1)
				{
					sbyte b84 = msg.reader().readByte();
					global::Char.myCharz().infoSpeacialSkill = new string[(int)b84][];
					global::Char.myCharz().imgSpeacialSkill = new short[(int)b84][];
					GameCanvas.panel.speacialTabName = new string[(int)b84][];
					for (int num212 = 0; num212 < (int)b84; num212++)
					{
						GameCanvas.panel.speacialTabName[num212] = new string[2];
						string[] array22 = Res.split(msg.reader().readUTF(), "\n", 0);
						if (array22.Length == 2)
						{
							GameCanvas.panel.speacialTabName[num212] = array22;
						}
						if (array22.Length == 1)
						{
							GameCanvas.panel.speacialTabName[num212][0] = array22[0];
							GameCanvas.panel.speacialTabName[num212][1] = string.Empty;
						}
						int num213 = (int)msg.reader().readByte();
						global::Char.myCharz().infoSpeacialSkill[num212] = new string[num213];
						global::Char.myCharz().imgSpeacialSkill[num212] = new short[num213];
						for (int num214 = 0; num214 < num213; num214++)
						{
							global::Char.myCharz().imgSpeacialSkill[num212][num214] = msg.reader().readShort();
							global::Char.myCharz().infoSpeacialSkill[num212][num214] = msg.reader().readUTF();
						}
					}
					GameCanvas.panel.tabName[25] = GameCanvas.panel.speacialTabName;
					GameCanvas.panel.setTypeSpeacialSkill();
					GameCanvas.panel.show();
				}
				break;
			}
			}
			sbyte command2 = msg.command;
			switch (command2 + 17)
			{
			case 0:
				GameCanvas.debug("SA88", 2);
				global::Char.myCharz().meDead = true;
				global::Char.myCharz().cPk = msg.reader().readByte();
				global::Char.myCharz().startDie(msg.reader().readShort(), msg.reader().readShort());
				try
				{
					global::Char.myCharz().cPower = msg.reader().readLong();
					global::Char.myCharz().applyCharLevelPercent();
				}
				catch (Exception ex27)
				{
					Cout.println("Loi tai ME_DIE " + msg.command);
				}
				global::Char.myCharz().countKill = 0;
				break;
			case 1:
				GameCanvas.debug("SA90", 2);
				if (global::Char.myCharz().wdx != 0 || global::Char.myCharz().wdy != 0)
				{
					global::Char.myCharz().cx = (int)global::Char.myCharz().wdx;
					global::Char.myCharz().cy = (int)global::Char.myCharz().wdy;
					global::Char.myCharz().wdx = (global::Char.myCharz().wdy = 0);
				}
				global::Char.myCharz().liveFromDead();
				global::Char.myCharz().isLockMove = false;
				global::Char.myCharz().meDead = false;
				break;
			default:
				switch (command2)
				{
				case 95:
				{
					GameCanvas.debug("SA77", 22);
					int num215 = msg.reader().readInt();
					global::Char.myCharz().xu += (long)num215;
					global::Char.myCharz().xuStr = Res.formatNumber(global::Char.myCharz().xu);
					GameScr.startFlyText((num215 <= 0) ? (string.Empty + num215) : ("+" + num215), global::Char.myCharz().cx, global::Char.myCharz().cy - global::Char.myCharz().ch - 10, 0, -2, mFont.YELLOW);
					break;
				}
				case 96:
					GameCanvas.debug("SA77a", 22);
					global::Char.myCharz().taskOrders.addElement(new TaskOrder(msg.reader().readByte(), msg.reader().readShort(), msg.reader().readShort(), msg.reader().readUTF(), msg.reader().readUTF(), msg.reader().readByte(), msg.reader().readByte()));
					break;
				case 97:
				{
					sbyte b85 = msg.reader().readByte();
					for (int num216 = 0; num216 < global::Char.myCharz().taskOrders.size(); num216++)
					{
						TaskOrder taskOrder = (TaskOrder)global::Char.myCharz().taskOrders.elementAt(num216);
						if (taskOrder.taskId == (int)b85)
						{
							taskOrder.count = (int)msg.reader().readShort();
							break;
						}
					}
					break;
				}
				default:
					switch (command2 + 75)
					{
					case 0:
					{
						Mob mob9 = null;
						try
						{
							mob9 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readUnsignedByte());
						}
						catch (Exception ex28)
						{
						}
						if (mob9 != null)
						{
							mob9.levelBoss = msg.reader().readByte();
							if ((int)mob9.levelBoss > 0)
							{
								mob9.typeSuperEff = Res.random(0, 3);
							}
						}
						break;
					}
					default:
						if (command2 != 18)
						{
							if (command2 != 19)
							{
								if (command2 != 44)
								{
									if (command2 != 45)
									{
										if (command2 != 66)
										{
											if (command2 == 74)
											{
												GameCanvas.debug("SA85", 2);
												Mob mob9 = null;
												try
												{
													mob9 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readUnsignedByte());
												}
												catch (Exception ex29)
												{
													Cout.println("Loi tai NPC CHANGE " + msg.command);
												}
												if (mob9 != null && mob9.status != 0 && mob9.status != 0)
												{
													mob9.status = 0;
													ServerEffect.addServerEffect(60, mob9.x, mob9.y, 1);
													ItemMap itemMap5 = new ItemMap(msg.reader().readShort(), msg.reader().readShort(), mob9.x, mob9.y, (int)msg.reader().readShort(), (int)msg.reader().readShort());
													GameScr.vItemMap.addElement(itemMap5);
													if (Res.abs(itemMap5.y - global::Char.myCharz().cy) < 24 && Res.abs(itemMap5.x - global::Char.myCharz().cx) < 24)
													{
														global::Char.myCharz().charFocus = null;
													}
												}
											}
										}
										else
										{
											Res.outz("ME DIE XP DOWN NOT IMPLEMENT YET!!!!!!!!!!!!!!!!!!!!!!!!!!");
										}
									}
									else
									{
										GameCanvas.debug("SA84", 2);
										Mob mob9 = null;
										try
										{
											mob9 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readUnsignedByte());
										}
										catch (Exception ex30)
										{
											Cout.println("Loi tai NPC_MISS  " + ex30.ToString());
										}
										if (mob9 != null)
										{
											mob9.hp = msg.reader().readLong();
											mob9.updateHp_bar();
											GameScr.startFlyText(mResources.miss, mob9.x, mob9.y - mob9.h, 0, -2, mFont.MISS);
										}
									}
								}
								else
								{
									GameCanvas.debug("SA91", 2);
									int num217 = msg.reader().readInt();
									string text34 = msg.reader().readUTF();
									Res.outz(string.Concat(new object[] { "user id= ", num217, " text= ", text34 }));
									if (global::Char.myCharz().charID == num217)
									{
										@char = global::Char.myCharz();
									}
									else
									{
										@char = GameScr.findCharInMap(num217);
									}
									if (@char == null)
									{
										return;
									}
									@char.addInfo(text34);
								}
							}
							else
							{
								global::Char.myCharz().countKill = (int)msg.reader().readUnsignedShort();
								global::Char.myCharz().countKillMax = (int)msg.reader().readUnsignedShort();
							}
						}
						else
						{
							sbyte b86 = msg.reader().readByte();
							for (int num218 = 0; num218 < (int)b86; num218++)
							{
								int num219 = msg.reader().readInt();
								int num220 = (int)msg.reader().readShort();
								int num221 = (int)msg.reader().readShort();
								long num222 = msg.reader().readLong();
								global::Char char13 = GameScr.findCharInMap(num219);
								if (char13 != null)
								{
									char13.cx = num220;
									char13.cy = num221;
									char13.cHP = (char13.cHPShow = num222);
									char13.lastUpdateTime = mSystem.currentTimeMillis();
								}
							}
						}
						break;
					case 2:
					{
						sbyte b87 = msg.reader().readByte();
						for (int num223 = 0; num223 < GameScr.vNpc.size(); num223++)
						{
							Npc npc6 = (Npc)GameScr.vNpc.elementAt(num223);
							if (npc6.template.npcTemplateId == (int)b87)
							{
								sbyte b88 = msg.reader().readByte();
								if ((int)b88 == 0)
								{
									npc6.isHide = true;
								}
								else
								{
									npc6.isHide = false;
								}
								break;
							}
						}
						break;
					}
					}
					break;
				}
				break;
			case 4:
			{
				GameCanvas.debug("SA82", 2);
				int num224 = (int)msg.reader().readUnsignedByte();
				if (num224 > GameScr.vMob.size() - 1 || num224 < 0)
				{
					return;
				}
				Mob mob9 = (Mob)GameScr.vMob.elementAt(num224);
				mob9.sys = (int)msg.reader().readByte();
				mob9.levelBoss = msg.reader().readByte();
				if ((int)mob9.levelBoss != 0)
				{
					mob9.typeSuperEff = Res.random(0, 3);
				}
				mob9.x = mob9.xFirst;
				mob9.y = mob9.yFirst;
				mob9.status = 5;
				mob9.injureThenDie = false;
				mob9.hp = msg.reader().readLong();
				mob9.maxHp = mob9.hp;
				mob9.updateHp_bar();
				ServerEffect.addServerEffect(60, mob9.x, mob9.y, 1);
				break;
			}
			case 5:
			{
				Res.outz("SERVER SEND MOB DIE");
				GameCanvas.debug("SA85", 2);
				Mob mob9 = null;
				try
				{
					mob9 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readUnsignedByte());
				}
				catch (Exception ex31)
				{
					Cout.println("LOi tai NPC_DIE cmd " + msg.command);
				}
				if (mob9 != null && mob9.status != 0 && mob9.status != 0)
				{
					mob9.startDie();
					try
					{
						long num225 = msg.reader().readLong();
						bool flag17 = msg.reader().readBool();
						if (flag17)
						{
							GameScr.startFlyText("-" + num225, mob9.x, mob9.y - mob9.h, 0, -2, mFont.FATAL);
						}
						else
						{
							GameScr.startFlyText("-" + num225, mob9.x, mob9.y - mob9.h, 0, -2, mFont.ORANGE);
						}
						sbyte b89 = msg.reader().readByte();
						for (int num226 = 0; num226 < (int)b89; num226++)
						{
							ItemMap itemMap6 = new ItemMap(msg.reader().readShort(), msg.reader().readShort(), mob9.x, mob9.y, (int)msg.reader().readShort(), (int)msg.reader().readShort());
							int num227 = msg.reader().readInt();
							itemMap6.playerId = num227;
							Res.outz(string.Concat(new object[]
							{
								"playerid= ",
								num227,
								" my id= ",
								global::Char.myCharz().charID
							}));
							GameScr.vItemMap.addElement(itemMap6);
							if (Res.abs(itemMap6.y - global::Char.myCharz().cy) < 24 && Res.abs(itemMap6.x - global::Char.myCharz().cx) < 24)
							{
								global::Char.myCharz().charFocus = null;
							}
						}
					}
					catch (Exception ex32)
					{
					}
				}
				break;
			}
			case 6:
			{
				GameCanvas.debug("SA86", 2);
				Mob mob9 = null;
				try
				{
					int num228 = (int)msg.reader().readUnsignedByte();
					mob9 = (Mob)GameScr.vMob.elementAt(num228);
				}
				catch (Exception ex33)
				{
					Res.outz(string.Concat(new object[] { "Loi tai NPC_ATTACK_ME ", msg.command, " err= ", ex33.StackTrace }));
				}
				if (mob9 != null)
				{
					global::Char.myCharz().isDie = false;
					global::Char.isLockKey = false;
					long num229 = msg.reader().readLong();
					long num230;
					try
					{
						num230 = msg.reader().readLong();
					}
					catch (Exception ex34)
					{
						num230 = 0L;
					}
					if (mob9.isBusyAttackSomeOne)
					{
						global::Char.myCharz().doInjure(num229, num230, false, true);
					}
					else
					{
						mob9.dame = num229;
						mob9.dameMp = num230;
						mob9.setAttack(global::Char.myCharz());
					}
				}
				break;
			}
			case 7:
			{
				GameCanvas.debug("SA87", 2);
				Mob mob9 = null;
				try
				{
					mob9 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readUnsignedByte());
				}
				catch (Exception ex35)
				{
				}
				GameCanvas.debug("SA87x1", 2);
				if (mob9 != null)
				{
					GameCanvas.debug("SA87x2", 2);
					@char = GameScr.findCharInMap(msg.reader().readInt());
					if (@char == null)
					{
						return;
					}
					GameCanvas.debug("SA87x3", 2);
					long num231 = msg.reader().readLong();
					mob9.dame = @char.cHP - num231;
					@char.cHPNew = num231;
					GameCanvas.debug("SA87x4", 2);
					try
					{
						@char.cMP = msg.reader().readLong();
					}
					catch (Exception ex36)
					{
					}
					GameCanvas.debug("SA87x5", 2);
					if (mob9.isBusyAttackSomeOne)
					{
						@char.doInjure(mob9.dame, 0L, false, true);
					}
					else
					{
						mob9.setAttack(@char);
					}
					GameCanvas.debug("SA87x6", 2);
				}
				break;
			}
			case 8:
			{
				GameCanvas.debug("SA83", 2);
				Mob mob9 = null;
				try
				{
					mob9 = (Mob)GameScr.vMob.elementAt((int)msg.reader().readUnsignedByte());
				}
				catch (Exception ex37)
				{
				}
				GameCanvas.debug("SA83v1", 2);
				if (mob9 != null)
				{
					mob9.hp = msg.reader().readLong();
					mob9.updateHp_bar();
					long num232 = msg.reader().readLong();
					if (num232 == 1L)
					{
						return;
					}
					if (num232 > 1L)
					{
						mob9.setInjure();
					}
					bool flag18 = false;
					try
					{
						flag18 = msg.reader().readBoolean();
					}
					catch (Exception ex38)
					{
					}
					sbyte b90 = msg.reader().readByte();
					if ((int)b90 != -1)
					{
						EffecMn.addEff(new Effect((int)b90, mob9.x, mob9.getY(), 3, 1, -1));
					}
					GameCanvas.debug("SA83v2", 2);
					if (flag18)
					{
						GameScr.startFlyText("-" + num232, mob9.x, mob9.getY() - mob9.getH(), 0, -2, mFont.FATAL);
					}
					else if (num232 == 0L)
					{
						mob9.x = mob9.xFirst;
						mob9.y = mob9.yFirst;
						GameScr.startFlyText(mResources.miss, mob9.x, mob9.getY() - mob9.getH(), 0, -2, mFont.MISS);
					}
					else if (num232 > 1L)
					{
						GameScr.startFlyText("-" + num232, mob9.x, mob9.getY() - mob9.getH(), 0, -2, mFont.ORANGE);
					}
				}
				GameCanvas.debug("SA83v3", 2);
				break;
			}
			case 9:
				GameCanvas.debug("SA89", 2);
				@char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char == null)
				{
					return;
				}
				@char.cPk = msg.reader().readByte();
				@char.waitToDie(msg.reader().readShort(), msg.reader().readShort());
				break;
			case 10:
			{
				GameCanvas.debug("SA80", 2);
				int num233 = msg.reader().readInt();
				int num234 = 0;
				while (num234 < GameScr.vCharInMap.size())
				{
					global::Char char14 = null;
					try
					{
						char14 = (global::Char)GameScr.vCharInMap.elementAt(num234);
					}
					catch (Exception ex39)
					{
						goto IL_9EE9;
					}
					goto IL_9E78;
					IL_9EE9:
					num234++;
					continue;
					IL_9E78:
					if (char14 == null)
					{
						goto IL_9EE9;
					}
					if (char14.charID != num233)
					{
						goto IL_9EE9;
					}
					GameCanvas.debug("SA8x2y" + num234, 2);
					char14.moveTo((int)msg.reader().readShort(), (int)msg.reader().readShort(), 0);
					char14.lastUpdateTime = mSystem.currentTimeMillis();
					break;
				}
				GameCanvas.debug("SA80x3", 2);
				break;
			}
			case 11:
			{
				GameCanvas.debug("SA81", 2);
				int num233 = msg.reader().readInt();
				for (int num235 = 0; num235 < GameScr.vCharInMap.size(); num235++)
				{
					global::Char char15 = (global::Char)GameScr.vCharInMap.elementAt(num235);
					if (char15 != null && char15.charID == num233)
					{
						if (!char15.isInvisiblez && !char15.isUsePlane)
						{
							ServerEffect.addServerEffect(60, char15.cx, char15.cy, 1);
						}
						if (!char15.isUsePlane)
						{
							GameScr.vCharInMap.removeElementAt(num235);
						}
						return;
					}
				}
				break;
			}
			case 12:
			{
				GameCanvas.debug("SA79", 2);
				int num236 = msg.reader().readInt();
				int num237 = msg.reader().readInt();
				global::Char char16;
				if (num237 != -100)
				{
					char16 = new global::Char();
					char16.charID = num236;
					char16.clanID = num237;
				}
				else
				{
					char16 = new Mabu();
					char16.charID = num236;
					char16.clanID = num237;
				}
				if (char16.clanID == -2)
				{
					char16.isCopy = true;
				}
				if (this.readCharInfo(char16, msg))
				{
					sbyte b91 = msg.reader().readByte();
					if (char16.cy <= 10 && (int)b91 != 0 && (int)b91 != 2)
					{
						Res.outz(string.Concat(new object[] { "nhân vật bay trên trời xuống x= ", char16.cx, " y= ", char16.cy }));
						Teleport teleport2 = new Teleport(char16.cx, char16.cy, char16.head, char16.cdir, 1, false, ((int)b91 != 1) ? ((int)b91) : char16.cgender);
						teleport2.id = char16.charID;
						char16.isTeleport = true;
						Teleport.addTeleport(teleport2);
					}
					if ((int)b91 == 2)
					{
						char16.show();
					}
					for (int num238 = 0; num238 < GameScr.vMob.size(); num238++)
					{
						Mob mob10 = (Mob)GameScr.vMob.elementAt(num238);
						if (mob10 != null && mob10.isMobMe && mob10.mobId == char16.charID)
						{
							Res.outz("co 1 con quai");
							char16.mobMe = mob10;
							char16.mobMe.x = char16.cx;
							char16.mobMe.y = char16.cy - 40;
							break;
						}
					}
					if (GameScr.findCharInMap(char16.charID) == null)
					{
						GameScr.vCharInMap.addElement(char16);
					}
					char16.isMonkey = msg.reader().readByte();
					short num239 = msg.reader().readShort();
					Res.outz("mount id= " + num239 + "+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
					if (num239 != -1)
					{
						char16.isHaveMount = true;
						if (num239 == 346 || num239 == 347 || num239 == 348)
						{
							char16.isMountVip = false;
						}
						else if (num239 == 349 || num239 == 350 || num239 == 351)
						{
							char16.isMountVip = true;
						}
						else if (num239 == 396)
						{
							char16.isEventMount = true;
						}
						else if (num239 == 532)
						{
							char16.isSpeacialMount = true;
						}
						else if (num239 >= global::Char.ID_NEW_MOUNT)
						{
							char16.idMount = num239;
						}
					}
					else
					{
						char16.isHaveMount = false;
					}
				}
				sbyte b92 = msg.reader().readByte();
				Res.outz("addplayer:   " + b92);
				char16.cFlag = b92;
				char16.isNhapThe = (int)msg.reader().readByte() == 1;
				try
				{
					char16.idAuraEff = msg.reader().readShort();
					char16.idEff_Set_Item = (short)msg.reader().readSByte();
					char16.idHat = msg.reader().readShort();
					if (char16.bag >= 201 && char16.bag < 255)
					{
						char16.addEffChar(new Effect(char16.bag, char16, 2, -1, 10, 1)
						{
							typeEff = 5
						});
					}
					else
					{
						for (int num240 = 0; num240 < 54; num240++)
						{
							char16.removeEffChar(0, 201 + num240);
						}
					}
				}
				catch (Exception ex40)
				{
					Res.outz("cmd: -5 err: " + ex40.StackTrace);
				}
				GameScr.gI().getFlagImage(char16.charID, char16.cFlag);
				break;
			}
			case 14:
			{
				GameCanvas.debug("SA78", 2);
				sbyte b93 = msg.reader().readByte();
				int num241 = msg.reader().readInt();
				if ((int)b93 == 0)
				{
					global::Char.myCharz().cPower += (long)num241;
				}
				if ((int)b93 == 1)
				{
					global::Char.myCharz().cTiemNang += (long)num241;
				}
				if ((int)b93 == 2)
				{
					global::Char.myCharz().cPower += (long)num241;
					global::Char.myCharz().cTiemNang += (long)num241;
				}
				global::Char.myCharz().applyCharLevelPercent();
				if ((int)global::Char.myCharz().cTypePk != 3)
				{
					GameScr.startFlyText(((num241 <= 0) ? string.Empty : "+") + num241, global::Char.myCharz().cx, global::Char.myCharz().cy - global::Char.myCharz().ch, 0, -4, mFont.GREEN);
					if (num241 > 0 && global::Char.myCharz().petFollow != null && global::Char.myCharz().petFollow.smallID == 5002)
					{
						ServerEffect.addServerEffect(55, global::Char.myCharz().petFollow.cmx, global::Char.myCharz().petFollow.cmy, 1);
						ServerEffect.addServerEffect(55, global::Char.myCharz().cx, global::Char.myCharz().cy, 1);
					}
				}
				break;
			}
			case 15:
			{
				GameCanvas.debug("SA77", 22);
				int num242 = msg.reader().readInt();
				global::Char.myCharz().yen += num242;
				GameScr.startFlyText((num242 <= 0) ? (string.Empty + num242) : ("+" + num242), global::Char.myCharz().cx, global::Char.myCharz().cy - global::Char.myCharz().ch - 10, 0, -2, mFont.YELLOW);
				break;
			}
			case 16:
			{
				GameCanvas.debug("SA77", 222);
				int num243 = msg.reader().readInt();
				global::Char.myCharz().xu += (long)num243;
				global::Char.myCharz().xuStr = Res.formatNumber(global::Char.myCharz().xu);
				global::Char.myCharz().yen -= num243;
				GameScr.startFlyText("+" + num243, global::Char.myCharz().cx, global::Char.myCharz().cy - global::Char.myCharz().ch - 10, 0, -2, mFont.YELLOW);
				break;
			}
			}
			GameCanvas.debug("SA92", 2);
		}
		catch (Exception ex41)
		{
			Res.err(string.Concat(new object[] { "[Controller] [error] ", ex41.StackTrace, " msg: ", ex41.Message, " cause ", ex41.Data }));
		}
		finally
		{
			if (msg != null)
			{
				msg.cleanup();
			}
		}
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x0003C360 File Offset: 0x0003A560
	private void readLogin(Message msg)
	{
		sbyte b = msg.reader().readByte();
		ChooseCharScr.playerData = new PlayerData[(int)b];
		Res.outz("[LEN] sl nguoi choi " + b);
		for (int i = 0; i < (int)b; i++)
		{
			int num = msg.reader().readInt();
			string text = msg.reader().readUTF();
			short num2 = msg.reader().readShort();
			short num3 = msg.reader().readShort();
			short num4 = msg.reader().readShort();
			long num5 = msg.reader().readLong();
			ChooseCharScr.playerData[i] = new PlayerData(num, text, num2, num3, num4, num5);
		}
		GameCanvas.chooseCharScr.switchToMe();
		GameCanvas.chooseCharScr.updateChooseCharacter((byte)b);
	}

	// Token: 0x060004D6 RID: 1238 RVA: 0x0003C428 File Offset: 0x0003A628
	private void createSkill(myReader d)
	{
		GameScr.vcSkill = d.readByte();
		GameScr.gI().sOptionTemplates = new SkillOptionTemplate[(int)d.readByte()];
		for (int i = 0; i < GameScr.gI().sOptionTemplates.Length; i++)
		{
			GameScr.gI().sOptionTemplates[i] = new SkillOptionTemplate();
			GameScr.gI().sOptionTemplates[i].id = i;
			GameScr.gI().sOptionTemplates[i].name = d.readUTF();
		}
		GameScr.nClasss = new NClass[(int)d.readByte()];
		for (int j = 0; j < GameScr.nClasss.Length; j++)
		{
			GameScr.nClasss[j] = new NClass();
			GameScr.nClasss[j].classId = j;
			GameScr.nClasss[j].name = d.readUTF();
			GameScr.nClasss[j].skillTemplates = new SkillTemplate[(int)d.readByte()];
			for (int k = 0; k < GameScr.nClasss[j].skillTemplates.Length; k++)
			{
				GameScr.nClasss[j].skillTemplates[k] = new SkillTemplate();
				GameScr.nClasss[j].skillTemplates[k].id = d.readByte();
				GameScr.nClasss[j].skillTemplates[k].name = d.readUTF();
				GameScr.nClasss[j].skillTemplates[k].maxPoint = (int)d.readByte();
				GameScr.nClasss[j].skillTemplates[k].manaUseType = (int)d.readByte();
				GameScr.nClasss[j].skillTemplates[k].type = (int)d.readByte();
				GameScr.nClasss[j].skillTemplates[k].iconId = (int)d.readShort();
				GameScr.nClasss[j].skillTemplates[k].damInfo = d.readUTF();
				int num = 130;
				if (GameCanvas.w == 128 || GameCanvas.h <= 208)
				{
					num = 100;
				}
				GameScr.nClasss[j].skillTemplates[k].description = mFont.tahoma_7_green2.splitFontArray(d.readUTF(), num);
				GameScr.nClasss[j].skillTemplates[k].skills = new Skill[(int)d.readByte()];
				for (int l = 0; l < GameScr.nClasss[j].skillTemplates[k].skills.Length; l++)
				{
					GameScr.nClasss[j].skillTemplates[k].skills[l] = new Skill();
					GameScr.nClasss[j].skillTemplates[k].skills[l].skillId = d.readShort();
					GameScr.nClasss[j].skillTemplates[k].skills[l].template = GameScr.nClasss[j].skillTemplates[k];
					GameScr.nClasss[j].skillTemplates[k].skills[l].point = (int)d.readByte();
					GameScr.nClasss[j].skillTemplates[k].skills[l].powRequire = d.readLong();
					GameScr.nClasss[j].skillTemplates[k].skills[l].manaUse = (int)d.readShort();
					GameScr.nClasss[j].skillTemplates[k].skills[l].coolDown = d.readInt();
					GameScr.nClasss[j].skillTemplates[k].skills[l].dx = (int)d.readShort();
					GameScr.nClasss[j].skillTemplates[k].skills[l].dy = (int)d.readShort();
					GameScr.nClasss[j].skillTemplates[k].skills[l].maxFight = (int)d.readByte();
					GameScr.nClasss[j].skillTemplates[k].skills[l].damage = d.readShort();
					GameScr.nClasss[j].skillTemplates[k].skills[l].price = d.readShort();
					GameScr.nClasss[j].skillTemplates[k].skills[l].moreInfo = d.readUTF();
					Skills.add(GameScr.nClasss[j].skillTemplates[k].skills[l]);
				}
			}
		}
	}

	// Token: 0x060004D7 RID: 1239 RVA: 0x0003C860 File Offset: 0x0003AA60
	private void createMap(myReader d)
	{
		GameScr.vcMap = d.readByte();
		TileMap.mapNames = new string[(int)d.readShort()];
		for (int i = 0; i < TileMap.mapNames.Length; i++)
		{
			TileMap.mapNames[i] = d.readUTF();
		}
		Npc.arrNpcTemplate = new NpcTemplate[(int)d.readByte()];
		sbyte b = 0;
		while ((int)b < Npc.arrNpcTemplate.Length)
		{
			Npc.arrNpcTemplate[(int)b] = new NpcTemplate();
			Npc.arrNpcTemplate[(int)b].npcTemplateId = (int)b;
			Npc.arrNpcTemplate[(int)b].name = d.readUTF();
			Npc.arrNpcTemplate[(int)b].headId = (int)d.readShort();
			Npc.arrNpcTemplate[(int)b].bodyId = (int)d.readShort();
			Npc.arrNpcTemplate[(int)b].legId = (int)d.readShort();
			Npc.arrNpcTemplate[(int)b].menu = new string[(int)d.readByte()][];
			for (int j = 0; j < Npc.arrNpcTemplate[(int)b].menu.Length; j++)
			{
				Npc.arrNpcTemplate[(int)b].menu[j] = new string[(int)d.readByte()];
				for (int k = 0; k < Npc.arrNpcTemplate[(int)b].menu[j].Length; k++)
				{
					Npc.arrNpcTemplate[(int)b].menu[j][k] = d.readUTF();
				}
			}
			b = (sbyte)((int)b + 1);
		}
		Mob.arrMobTemplate = new MobTemplate[(int)d.readShort()];
		for (int l = 0; l < Mob.arrMobTemplate.Length; l++)
		{
			Mob.arrMobTemplate[l] = new MobTemplate();
			Mob.arrMobTemplate[l].mobTemplateId = l;
			Mob.arrMobTemplate[l].type = d.readByte();
			Mob.arrMobTemplate[l].name = d.readUTF();
			Mob.arrMobTemplate[l].hp = d.readLong();
			Mob.arrMobTemplate[l].rangeMove = d.readByte();
			Mob.arrMobTemplate[l].speed = d.readByte();
			Mob.arrMobTemplate[l].dartType = d.readByte();
		}
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x0003CA88 File Offset: 0x0003AC88
	private void createData(myReader d, bool isSaveRMS)
	{
		GameScr.vcData = d.readByte();
		if (isSaveRMS)
		{
			Rms.saveRMS("NR_dart", NinjaUtil.readByteArray(d));
			Rms.saveRMS("NR_arrow", NinjaUtil.readByteArray(d));
			Rms.saveRMS("NR_effect", NinjaUtil.readByteArray(d));
			Rms.saveRMS("NR_image", NinjaUtil.readByteArray(d));
			Rms.saveRMS("NR_part", NinjaUtil.readByteArray(d));
			Rms.saveRMS("NR_skill", NinjaUtil.readByteArray(d));
			Rms.DeleteStorage("NRdata");
		}
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x0003CB10 File Offset: 0x0003AD10
	private Image createImage(sbyte[] arr)
	{
		try
		{
			return Image.createImage(arr, 0, arr.Length);
		}
		catch (Exception ex)
		{
		}
		return null;
	}

	// Token: 0x060004DA RID: 1242 RVA: 0x0003CB48 File Offset: 0x0003AD48
	public int[] arrayByte2Int(sbyte[] b)
	{
		int[] array = new int[b.Length];
		for (int i = 0; i < b.Length; i++)
		{
			int num = (int)b[i];
			if (num < 0)
			{
				num += 256;
			}
			array[i] = num;
		}
		return array;
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x0003CB8C File Offset: 0x0003AD8C
	public void readClanMsg(Message msg, int index)
	{
		try
		{
			ClanMessage clanMessage = new ClanMessage();
			sbyte b = msg.reader().readByte();
			clanMessage.type = (int)b;
			clanMessage.id = msg.reader().readInt();
			clanMessage.playerId = msg.reader().readInt();
			clanMessage.playerName = msg.reader().readUTF();
			clanMessage.role = msg.reader().readByte();
			clanMessage.time = (long)(msg.reader().readInt() + 1000000000);
			bool flag = false;
			GameScr.isNewClanMessage = false;
			if ((int)b == 0)
			{
				string text = msg.reader().readUTF();
				GameScr.isNewClanMessage = true;
				if (mFont.tahoma_7.getWidth(text) > Panel.WIDTH_PANEL - 60)
				{
					clanMessage.chat = mFont.tahoma_7.splitFontArray(text, Panel.WIDTH_PANEL - 10);
				}
				else
				{
					clanMessage.chat = new string[1];
					clanMessage.chat[0] = text;
				}
				clanMessage.color = msg.reader().readByte();
			}
			else if ((int)b == 1)
			{
				clanMessage.recieve = (int)msg.reader().readByte();
				clanMessage.maxCap = (int)msg.reader().readByte();
				flag = (int)msg.reader().readByte() == 1;
				if (flag)
				{
					GameScr.isNewClanMessage = true;
				}
				if (clanMessage.playerId != global::Char.myCharz().charID)
				{
					if (clanMessage.recieve < clanMessage.maxCap)
					{
						clanMessage.option = new string[] { mResources.donate };
					}
					else
					{
						clanMessage.option = null;
					}
				}
				if (GameCanvas.panel.cp != null)
				{
					GameCanvas.panel.updateRequest(clanMessage.recieve, clanMessage.maxCap);
				}
			}
			else if ((int)b == 2 && (int)global::Char.myCharz().role == 0)
			{
				GameScr.isNewClanMessage = true;
				clanMessage.option = new string[]
				{
					mResources.CANCEL,
					mResources.receive
				};
			}
			if (GameCanvas.currentScreen != GameScr.instance)
			{
				GameScr.isNewClanMessage = false;
			}
			else if (GameCanvas.panel.isShow && GameCanvas.panel.type == 0 && GameCanvas.panel.currentTabIndex == 3)
			{
				GameScr.isNewClanMessage = false;
			}
			ClanMessage.addMessage(clanMessage, index, flag);
		}
		catch (Exception ex)
		{
			Cout.println("LOI TAI CMD -= " + msg.command);
		}
	}

	// Token: 0x060004DC RID: 1244 RVA: 0x0003CE28 File Offset: 0x0003B028
	public void loadCurrMap(sbyte teleport3)
	{
		Res.outz("[CONTROLER] start load map " + teleport3);
		GameScr.gI().auto = 0;
		GameScr.isChangeZone = false;
		CreateCharScr.instance = null;
		GameScr.info1.isUpdate = false;
		GameScr.info2.isUpdate = false;
		GameScr.lockTick = 0;
		GameCanvas.panel.isShow = false;
		SoundMn.gI().stopAll();
		if (!GameScr.isLoadAllData && !CreateCharScr.isCreateChar)
		{
			GameScr.gI().initSelectChar();
		}
		GameScr.loadCamera(false, ((int)teleport3 != 1) ? (-1) : global::Char.myCharz().cx, ((int)teleport3 != 0) ? 0 : (-1));
		TileMap.loadMainTile();
		TileMap.loadMap(TileMap.tileID);
		Res.outz("LOAD GAMESCR 2");
		global::Char.myCharz().cvx = 0;
		global::Char.myCharz().statusMe = 4;
		global::Char.myCharz().currentMovePoint = null;
		global::Char.myCharz().mobFocus = null;
		global::Char.myCharz().charFocus = null;
		global::Char.myCharz().npcFocus = null;
		global::Char.myCharz().itemFocus = null;
		global::Char.myCharz().skillPaint = null;
		global::Char.myCharz().setMabuHold(false);
		global::Char.myCharz().skillPaintRandomPaint = null;
		GameCanvas.clearAllPointerEvent();
		if (global::Char.myCharz().cy >= TileMap.pxh - 100)
		{
			global::Char.myCharz().isFlyUp = true;
			global::Char.myCharz().cx += Res.abs(Res.random(0, 80));
			Service.gI().charMove();
		}
		GameScr.gI().loadGameScr();
		GameCanvas.loadBG(TileMap.bgID);
		global::Char.isLockKey = false;
		Res.outz("cy= " + global::Char.myCharz().cy + "---------------------------------------------");
		for (int i = 0; i < global::Char.myCharz().vEff.size(); i++)
		{
			EffectChar effectChar = (EffectChar)global::Char.myCharz().vEff.elementAt(i);
			if ((int)effectChar.template.type == 10)
			{
				global::Char.isLockKey = true;
				break;
			}
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
		GameScr.gI().dHP = global::Char.myCharz().cHP;
		GameScr.gI().dMP = global::Char.myCharz().cMP;
		global::Char.ischangingMap = false;
		GameScr.gI().switchToMe();
		if (global::Char.myCharz().cy <= 10 && (int)teleport3 != 0 && (int)teleport3 != 2)
		{
			Teleport teleport4 = new Teleport(global::Char.myCharz().cx, global::Char.myCharz().cy, global::Char.myCharz().head, global::Char.myCharz().cdir, 1, true, ((int)teleport3 != 1) ? ((int)teleport3) : global::Char.myCharz().cgender);
			Teleport.addTeleport(teleport4);
			global::Char.myCharz().isTeleport = true;
		}
		if ((int)teleport3 == 2)
		{
			global::Char.myCharz().show();
		}
		if (GameScr.gI().isRongThanXuatHien)
		{
			if (TileMap.mapID == GameScr.gI().mapRID && TileMap.zoneID == GameScr.gI().zoneRID)
			{
				GameScr.gI().callRongThan(GameScr.gI().xR, GameScr.gI().yR);
			}
			if (mGraphics.zoomLevel > 1)
			{
				GameScr.gI().doiMauTroi();
			}
		}
		InfoDlg.hide();
		InfoDlg.show(TileMap.mapName, mResources.zone + " " + TileMap.zoneID, 30);
		GameCanvas.endDlg();
		GameCanvas.isLoading = false;
		Hint.clickMob();
		Hint.clickNpc();
		GameCanvas.debug("SA75x9", 2);
		GameCanvas.isRequestMapID = 2;
		GameCanvas.waitingTimeChangeMap = mSystem.currentTimeMillis() + 1000L;
		Res.outz("[CONTROLLER] loadMap DONE!!!!!!!!!");
	}

	// Token: 0x060004DD RID: 1245 RVA: 0x0003D1E8 File Offset: 0x0003B3E8
	public void loadInfoMap(Message msg)
	{
		try
		{
			if (mGraphics.zoomLevel == 1)
			{
				SmallImage.clearHastable();
			}
			global::Char.myCharz().cx = (global::Char.myCharz().cxSend = (global::Char.myCharz().cxFocus = (int)msg.reader().readShort()));
			global::Char.myCharz().cy = (global::Char.myCharz().cySend = (global::Char.myCharz().cyFocus = (int)msg.reader().readShort()));
			global::Char.myCharz().xSd = global::Char.myCharz().cx;
			global::Char.myCharz().ySd = global::Char.myCharz().cy;
			Res.outz(string.Concat(new object[]
			{
				"head= ",
				global::Char.myCharz().head,
				" body= ",
				global::Char.myCharz().body,
				" left= ",
				global::Char.myCharz().leg,
				" x= ",
				global::Char.myCharz().cx,
				" y= ",
				global::Char.myCharz().cy,
				" chung toc= ",
				global::Char.myCharz().cgender
			}));
			if (global::Char.myCharz().cx >= 0 && global::Char.myCharz().cx <= 100)
			{
				global::Char.myCharz().cdir = 1;
			}
			else if (global::Char.myCharz().cx >= TileMap.tmw - 100 && global::Char.myCharz().cx <= TileMap.tmw)
			{
				global::Char.myCharz().cdir = -1;
			}
			GameCanvas.debug("SA75x4", 2);
			int num = (int)msg.reader().readByte();
			Res.outz("vGo size= " + num);
			if (!GameScr.info1.isDone)
			{
				GameScr.info1.cmx = global::Char.myCharz().cx - GameScr.cmx;
				GameScr.info1.cmy = global::Char.myCharz().cy - GameScr.cmy;
			}
			for (int i = 0; i < num; i++)
			{
				Waypoint waypoint = new Waypoint(msg.reader().readShort(), msg.reader().readShort(), msg.reader().readShort(), msg.reader().readShort(), msg.reader().readBoolean(), msg.reader().readBoolean(), msg.reader().readUTF());
				if ((TileMap.mapID == 21 || TileMap.mapID == 22 || TileMap.mapID == 23) && waypoint.minX >= 0 && waypoint.minX <= 24)
				{
				}
			}
			Resources.UnloadUnusedAssets();
			GC.Collect();
			GameCanvas.debug("SA75x5", 2);
			num = (int)msg.reader().readByte();
			Mob.newMob.removeAllElements();
			sbyte b = 0;
			while ((int)b < num)
			{
				Mob mob = new Mob((int)b, msg.reader().readBoolean(), msg.reader().readBoolean(), msg.reader().readBoolean(), msg.reader().readBoolean(), msg.reader().readBoolean(), (int)msg.reader().readShort(), (int)msg.reader().readByte(), msg.reader().readLong(), msg.reader().readByte(), msg.reader().readLong(), msg.reader().readShort(), msg.reader().readShort(), msg.reader().readByte(), msg.reader().readByte());
				mob.xSd = mob.x;
				mob.ySd = mob.y;
				mob.isBoss = msg.reader().readBoolean();
				if ((int)Mob.arrMobTemplate[mob.templateId].type != 0)
				{
					if ((int)b % 3 == 0)
					{
						mob.dir = -1;
					}
					else
					{
						mob.dir = 1;
					}
					mob.x += 10 - (int)b % 20;
				}
				mob.isMobMe = false;
				BigBoss bigBoss = null;
				BachTuoc bachTuoc = null;
				BigBoss2 bigBoss2 = null;
				NewBoss newBoss = null;
				if (mob.templateId == 70)
				{
					bigBoss = new BigBoss((int)b, (short)mob.x, (short)mob.y, 70, mob.hp, mob.maxHp, mob.sys);
				}
				if (mob.templateId == 71)
				{
					bachTuoc = new BachTuoc((int)b, (short)mob.x, (short)mob.y, 71, mob.hp, mob.maxHp, mob.sys);
				}
				if (mob.templateId == 72)
				{
					bigBoss2 = new BigBoss2((int)b, (short)mob.x, (short)mob.y, 72, mob.hp, mob.maxHp, 3);
				}
				if (mob.isBoss)
				{
					newBoss = new NewBoss((int)b, (short)mob.x, (short)mob.y, mob.templateId, mob.hp, mob.maxHp, mob.sys);
				}
				if (newBoss != null)
				{
					GameScr.vMob.addElement(newBoss);
				}
				else if (bigBoss != null)
				{
					GameScr.vMob.addElement(bigBoss);
				}
				else if (bachTuoc != null)
				{
					GameScr.vMob.addElement(bachTuoc);
				}
				else if (bigBoss2 != null)
				{
					GameScr.vMob.addElement(bigBoss2);
				}
				else
				{
					GameScr.vMob.addElement(mob);
				}
				b = (sbyte)((int)b + 1);
			}
			if (global::Char.myCharz().mobMe != null && GameScr.findMobInMap(global::Char.myCharz().mobMe.mobId) == null)
			{
				global::Char.myCharz().mobMe.getData();
				global::Char.myCharz().mobMe.x = global::Char.myCharz().cx;
				global::Char.myCharz().mobMe.y = global::Char.myCharz().cy - 40;
				GameScr.vMob.addElement(global::Char.myCharz().mobMe);
			}
			num = (int)msg.reader().readByte();
			byte b2 = 0;
			while ((int)b2 < num)
			{
				b2 += 1;
			}
			GameCanvas.debug("SA75x6", 2);
			num = (int)msg.reader().readByte();
			Res.outz("NPC size= " + num);
			for (int j = 0; j < num; j++)
			{
				sbyte b3 = msg.reader().readByte();
				short num2 = msg.reader().readShort();
				short num3 = msg.reader().readShort();
				sbyte b4 = msg.reader().readByte();
				short num4 = msg.reader().readShort();
				if ((int)b4 != 6)
				{
					if ((global::Char.myCharz().taskMaint.taskId >= 7 && (global::Char.myCharz().taskMaint.taskId != 7 || global::Char.myCharz().taskMaint.index > 1)) || ((int)b4 != 7 && (int)b4 != 8 && (int)b4 != 9))
					{
						if (global::Char.myCharz().taskMaint.taskId >= 6 || (int)b4 != 16)
						{
							if ((int)b4 == 4)
							{
								GameScr.gI().magicTree = new MagicTree(j, (int)b3, (int)num2, (int)num3, (int)b4, (int)num4);
								Service.gI().magicTree(2);
								GameScr.vNpc.addElement(GameScr.gI().magicTree);
							}
							else
							{
								Npc npc = new Npc(j, (int)b3, (int)num2, (int)(num3 + 3), (int)b4, (int)num4);
								GameScr.vNpc.addElement(npc);
							}
						}
					}
				}
			}
			GameCanvas.debug("SA75x7", 2);
			num = (int)msg.reader().readByte();
			string text = string.Empty;
			Res.outz("item size = " + num);
			text = text + "item: " + num;
			for (int k = 0; k < num; k++)
			{
				short num5 = msg.reader().readShort();
				short num6 = msg.reader().readShort();
				int num7 = (int)msg.reader().readShort();
				int num8 = (int)msg.reader().readShort();
				int num9 = msg.reader().readInt();
				short num10 = 0;
				if (num9 == -2)
				{
					num10 = msg.reader().readShort();
				}
				ItemMap itemMap = new ItemMap(num9, num5, num6, num7, num8, num10);
				bool flag = false;
				for (int l = 0; l < GameScr.vItemMap.size(); l++)
				{
					ItemMap itemMap2 = (ItemMap)GameScr.vItemMap.elementAt(l);
					if (itemMap2.itemMapID == itemMap.itemMapID)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					GameScr.vItemMap.addElement(itemMap);
				}
				text = text + num6 + ",";
			}
			Res.err("sl item on map " + text + "\n");
			TileMap.vCurrItem.removeAllElements();
			if (mGraphics.zoomLevel == 1)
			{
				BgItem.clearHashTable();
			}
			BgItem.vKeysNew.removeAllElements();
			if (!GameCanvas.lowGraphic || (GameCanvas.lowGraphic && TileMap.isVoDaiMap()) || TileMap.mapID == 45 || TileMap.mapID == 46 || TileMap.mapID == 47 || TileMap.mapID == 48 || TileMap.mapID == 120 || TileMap.mapID == 128 || TileMap.mapID == 170 || TileMap.mapID == 49)
			{
				short num11 = msg.reader().readShort();
				text = "item high graphic: ";
				for (int m = 0; m < (int)num11; m++)
				{
					short num12 = msg.reader().readShort();
					short num13 = msg.reader().readShort();
					short num14 = msg.reader().readShort();
					if (TileMap.getBIById((int)num12) != null)
					{
						BgItem bibyId = TileMap.getBIById((int)num12);
						BgItem bgItem = new BgItem();
						bgItem.id = (int)num12;
						bgItem.idImage = bibyId.idImage;
						bgItem.dx = bibyId.dx;
						bgItem.dy = bibyId.dy;
						bgItem.x = (int)num13 * (int)TileMap.size;
						bgItem.y = (int)num14 * (int)TileMap.size;
						bgItem.layer = bibyId.layer;
						if (TileMap.isExistMoreOne(bgItem.id))
						{
							bgItem.trans = ((m % 2 != 0) ? 2 : 0);
							if (TileMap.mapID == 45)
							{
								bgItem.trans = 0;
							}
						}
						if (!BgItem.imgNew.containsKey(bgItem.idImage + string.Empty))
						{
							if (mGraphics.zoomLevel == 1)
							{
								Image image = GameCanvas.loadImage("/mapBackGround/" + bgItem.idImage + ".png");
								if (image == null)
								{
									image = Image.createRGBImage(new int[1], 1, 1, true);
									Service.gI().getBgTemplate(bgItem.idImage);
								}
								BgItem.imgNew.put(bgItem.idImage + string.Empty, image);
							}
							else
							{
								bool flag2 = false;
								sbyte[] array = Rms.loadRMS(mGraphics.zoomLevel + "bgItem" + bgItem.idImage);
								if (array != null)
								{
									if (BgItem.newSmallVersion != null)
									{
										Res.outz(string.Concat(new object[]
										{
											"Small  last= ",
											array.Length % 127,
											"new Version= ",
											BgItem.newSmallVersion[(int)bgItem.idImage]
										}));
										if (array.Length % 127 != (int)BgItem.newSmallVersion[(int)bgItem.idImage])
										{
											flag2 = true;
										}
									}
									if (!flag2)
									{
										Image image = Image.createImage(array, 0, array.Length);
										if (image != null)
										{
											BgItem.imgNew.put(bgItem.idImage + string.Empty, image);
										}
										else
										{
											flag2 = true;
										}
									}
								}
								else
								{
									flag2 = true;
								}
								if (flag2)
								{
									Image image = GameCanvas.loadImage("/mapBackGround/" + bgItem.idImage + ".png");
									if (image == null)
									{
										image = Image.createRGBImage(new int[1], 1, 1, true);
										Service.gI().getBgTemplate(bgItem.idImage);
									}
									BgItem.imgNew.put(bgItem.idImage + string.Empty, image);
								}
							}
							BgItem.vKeysLast.addElement(bgItem.idImage + string.Empty);
						}
						if (!BgItem.isExistKeyNews(bgItem.idImage + string.Empty))
						{
							BgItem.vKeysNew.addElement(bgItem.idImage + string.Empty);
						}
						bgItem.changeColor();
						TileMap.vCurrItem.addElement(bgItem);
					}
					text = text + num12 + ",";
				}
				Res.err("item High Graphics: " + text);
				for (int n = 0; n < BgItem.vKeysLast.size(); n++)
				{
					string text2 = (string)BgItem.vKeysLast.elementAt(n);
					if (!BgItem.isExistKeyNews(text2))
					{
						BgItem.imgNew.remove(text2);
						if (BgItem.imgNew.containsKey(text2 + "blend" + 1))
						{
							BgItem.imgNew.remove(text2 + "blend" + 1);
						}
						if (BgItem.imgNew.containsKey(text2 + "blend" + 3))
						{
							BgItem.imgNew.remove(text2 + "blend" + 3);
						}
						BgItem.vKeysLast.removeElementAt(n);
						n--;
					}
				}
				BackgroudEffect.isFog = false;
				BackgroudEffect.nCloud = 0;
				EffecMn.vEff.removeAllElements();
				BackgroudEffect.vBgEffect.removeAllElements();
				Effect.newEff.removeAllElements();
				short num15 = msg.reader().readShort();
				for (int num16 = 0; num16 < (int)num15; num16++)
				{
					string text3 = msg.reader().readUTF();
					string text4 = msg.reader().readUTF();
					this.keyValueAction(text3, text4);
				}
			}
			else
			{
				short num17 = msg.reader().readShort();
				for (int num18 = 0; num18 < (int)num17; num18++)
				{
					short num19 = msg.reader().readShort();
					short num20 = msg.reader().readShort();
					short num21 = msg.reader().readShort();
				}
				short num22 = msg.reader().readShort();
				for (int num23 = 0; num23 < (int)num22; num23++)
				{
					string text5 = msg.reader().readUTF();
					string text6 = msg.reader().readUTF();
				}
			}
			TileMap.bgType = (int)msg.reader().readByte();
			sbyte b5 = msg.reader().readByte();
			this.loadCurrMap(b5);
			GameCanvas.debug("SA75x8", 2);
		}
		catch (Exception ex)
		{
			Res.err(">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>> Loadmap khong thanh cong");
			GameCanvas.instance.doResetToLoginScr(GameCanvas.serverScreen);
			ServerListScreen.waitToLogin = true;
			GameCanvas.endDlg();
		}
		GameCanvas.isLoading = false;
		Res.err(">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>> Loadmap thanh cong");
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x0003E1D4 File Offset: 0x0003C3D4
	public void keyValueAction(string key, string value)
	{
		if (key.Equals("eff"))
		{
			if (Panel.graphics > 0)
			{
				return;
			}
			string[] array = Res.split(value, ".", 0);
			int num = int.Parse(array[0]);
			int num2 = int.Parse(array[1]);
			int num3 = int.Parse(array[2]);
			int num4 = int.Parse(array[3]);
			int num5;
			int num6;
			if (array.Length <= 4)
			{
				num5 = -1;
				num6 = 1;
			}
			else
			{
				num5 = int.Parse(array[4]);
				num6 = int.Parse(array[5]);
			}
			Effect effect = new Effect(num, num3, num4, num2, num5, num6);
			if (array.Length > 6)
			{
				effect.typeEff = int.Parse(array[6]);
				if (array.Length > 7)
				{
					effect.indexFrom = int.Parse(array[7]);
					effect.indexTo = int.Parse(array[8]);
				}
			}
			EffecMn.addEff(effect);
		}
		else if (key.Equals("beff"))
		{
			if (Panel.graphics > 1)
			{
				return;
			}
			BackgroudEffect.addEffect(int.Parse(value));
		}
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x0003E2DC File Offset: 0x0003C4DC
	public void messageNotMap(Message msg)
	{
		GameCanvas.debug("SA6", 2);
		try
		{
			sbyte b = msg.reader().readByte();
			Res.outz("---messageNotMap : " + b);
			switch (b)
			{
			case 4:
			{
				GameCanvas.debug("SA8", 2);
				GameCanvas.loginScr.savePass();
				GameScr.isAutoPlay = false;
				GameScr.canAutoPlay = false;
				LoginScr.isUpdateAll = true;
				LoginScr.isUpdateData = true;
				LoginScr.isUpdateMap = true;
				LoginScr.isUpdateSkill = true;
				LoginScr.isUpdateItem = true;
				GameScr.vsData = msg.reader().readByte();
				GameScr.vsMap = msg.reader().readByte();
				GameScr.vsSkill = msg.reader().readByte();
				GameScr.vsItem = msg.reader().readByte();
				sbyte b2 = msg.reader().readByte();
				if (GameCanvas.loginScr.isLogin2)
				{
					Rms.saveRMSString("acc", string.Empty);
					Rms.saveRMSString("pass", string.Empty);
				}
				else
				{
					Rms.saveRMSString("userAo" + ServerListScreen.ipSelect, string.Empty);
				}
				if ((int)GameScr.vsData != (int)GameScr.vcData)
				{
					GameScr.isLoadAllData = false;
					Service.gI().updateData();
				}
				else
				{
					try
					{
						LoginScr.isUpdateData = false;
					}
					catch (Exception ex)
					{
						GameScr.vcData = -1;
						Service.gI().updateData();
					}
				}
				if ((int)GameScr.vsMap != (int)GameScr.vcMap)
				{
					GameScr.isLoadAllData = false;
					Service.gI().updateMap();
				}
				else
				{
					try
					{
						if (!GameScr.isLoadAllData)
						{
							DataInputStream dataInputStream = new DataInputStream(Rms.loadRMS("NRmap"));
							this.createMap(dataInputStream.r);
						}
						LoginScr.isUpdateMap = false;
					}
					catch (Exception ex2)
					{
						GameScr.vcMap = -1;
						Service.gI().updateMap();
					}
				}
				if ((int)GameScr.vsSkill != (int)GameScr.vcSkill)
				{
					GameScr.isLoadAllData = false;
					Service.gI().updateSkill();
				}
				else
				{
					try
					{
						if (!GameScr.isLoadAllData)
						{
							DataInputStream dataInputStream2 = new DataInputStream(Rms.loadRMS("NRskill"));
							this.createSkill(dataInputStream2.r);
						}
						LoginScr.isUpdateSkill = false;
					}
					catch (Exception ex3)
					{
						GameScr.vcSkill = -1;
						Service.gI().updateSkill();
					}
				}
				if ((int)GameScr.vsItem != (int)GameScr.vcItem)
				{
					GameScr.isLoadAllData = false;
					Service.gI().updateItem();
				}
				else
				{
					try
					{
						DataInputStream dataInputStream3 = new DataInputStream(Rms.loadRMS("NRitem0"));
						this.loadItemNew(dataInputStream3.r, 0, false);
						DataInputStream dataInputStream4 = new DataInputStream(Rms.loadRMS("NRitem1"));
						this.loadItemNew(dataInputStream4.r, 1, false);
						DataInputStream dataInputStream5 = new DataInputStream(Rms.loadRMS("NRitem100"));
						this.loadItemNew(dataInputStream5.r, 100, false);
						LoginScr.isUpdateItem = false;
					}
					catch (Exception ex4)
					{
						GameScr.vcItem = -1;
						Service.gI().updateItem();
					}
					try
					{
						DataInputStream dataInputStream6 = new DataInputStream(Rms.loadRMS("NRitem101"));
						this.loadItemNew(dataInputStream6.r, 101, false);
					}
					catch (Exception ex5)
					{
					}
				}
				if ((int)GameScr.vsData == (int)GameScr.vcData && (int)GameScr.vsMap == (int)GameScr.vcMap && (int)GameScr.vsSkill == (int)GameScr.vcSkill && (int)GameScr.vsItem == (int)GameScr.vcItem)
				{
					if (!GameScr.isLoadAllData)
					{
						GameScr.gI().readDart();
						GameScr.gI().readEfect();
						GameScr.gI().readArrow();
						GameScr.gI().readSkill();
					}
					Service.gI().clientOk();
				}
				sbyte b3 = msg.reader().readByte();
				Res.outz("CAPTION LENT= " + b3);
				GameScr.exps = new long[(int)b3];
				for (int i = 0; i < GameScr.exps.Length; i++)
				{
					GameScr.exps[i] = msg.reader().readLong();
				}
				break;
			}
			default:
				switch (b)
				{
				case 35:
					GameCanvas.endDlg();
					GameScr.gI().resetButton();
					GameScr.info1.addInfo(msg.reader().readUTF(), 0);
					break;
				case 36:
					GameScr.typeActive = msg.reader().readByte();
					Res.outz("load Me Active: " + GameScr.typeActive);
					break;
				}
				break;
			case 6:
			{
				Res.outz("GET UPDATE_MAP " + msg.reader().available() + " bytes");
				msg.reader().mark(500000);
				this.createMap(msg.reader());
				msg.reader().reset();
				sbyte[] array = new sbyte[msg.reader().available()];
				msg.reader().readFully(ref array);
				Rms.saveRMS("NRmap", array);
				sbyte[] array2 = new sbyte[] { GameScr.vcMap };
				Rms.saveRMS("NRmapVersion", array2);
				LoginScr.isUpdateMap = false;
				if ((int)GameScr.vsData == (int)GameScr.vcData && (int)GameScr.vsMap == (int)GameScr.vcMap && (int)GameScr.vsSkill == (int)GameScr.vcSkill && (int)GameScr.vsItem == (int)GameScr.vcItem)
				{
					GameScr.gI().readDart();
					GameScr.gI().readEfect();
					GameScr.gI().readArrow();
					GameScr.gI().readSkill();
					Service.gI().clientOk();
				}
				break;
			}
			case 7:
			{
				Res.outz("GET UPDATE_SKILL " + msg.reader().available() + " bytes");
				msg.reader().mark(500000);
				this.createSkill(msg.reader());
				msg.reader().reset();
				sbyte[] array3 = new sbyte[msg.reader().available()];
				msg.reader().readFully(ref array3);
				Rms.saveRMS("NRskill", array3);
				sbyte[] array4 = new sbyte[] { GameScr.vcSkill };
				Rms.saveRMS("NRskillVersion", array4);
				LoginScr.isUpdateSkill = false;
				if ((int)GameScr.vsData == (int)GameScr.vcData && (int)GameScr.vsMap == (int)GameScr.vcMap && (int)GameScr.vsSkill == (int)GameScr.vcSkill && (int)GameScr.vsItem == (int)GameScr.vcItem)
				{
					GameScr.gI().readDart();
					GameScr.gI().readEfect();
					GameScr.gI().readArrow();
					GameScr.gI().readSkill();
					Service.gI().clientOk();
				}
				break;
			}
			case 8:
				Res.outz("GET UPDATE_ITEM " + msg.reader().available() + " bytes");
				this.createItemNew(msg.reader());
				break;
			case 9:
				GameCanvas.debug("SA11", 2);
				break;
			case 10:
				try
				{
					global::Char.isLoadingMap = true;
					Res.outz("REQUEST MAP TEMPLATE");
					GameCanvas.isLoading = true;
					TileMap.maps = null;
					TileMap.types = null;
					mSystem.gcc();
					GameCanvas.debug("SA99", 2);
					TileMap.tmw = (int)msg.reader().readByte();
					TileMap.tmh = (int)msg.reader().readByte();
					TileMap.maps = new int[TileMap.tmw * TileMap.tmh];
					Res.err("   M apsize= " + TileMap.tmw * TileMap.tmh);
					for (int j = 0; j < TileMap.maps.Length; j++)
					{
						int num = (int)msg.reader().readByte();
						if (num < 0)
						{
							num += 256;
						}
						TileMap.maps[j] = (int)((ushort)num);
					}
					TileMap.types = new int[TileMap.maps.Length];
					msg = this.messWait;
					this.loadInfoMap(msg);
					try
					{
						sbyte b4 = msg.reader().readByte();
						TileMap.isMapDouble = (int)b4 != 0;
					}
					catch (Exception ex6)
					{
						Res.err(" 1 LOI TAI CASE REQUEST_MAPTEMPLATE " + ex6.ToString());
					}
				}
				catch (Exception ex7)
				{
					Res.err("2 LOI TAI CASE REQUEST_MAPTEMPLATE " + ex7.ToString());
				}
				msg.cleanup();
				this.messWait.cleanup();
				msg = (this.messWait = null);
				GameScr.gI().switchToMe();
				break;
			case 16:
				MoneyCharge.gI().switchToMe();
				break;
			case 17:
				GameCanvas.debug("SYB123", 2);
				global::Char.myCharz().clearTask();
				break;
			case 18:
			{
				GameCanvas.isLoading = false;
				GameCanvas.endDlg();
				int num2 = msg.reader().readInt();
				GameCanvas.inputDlg.show(mResources.changeNameChar, new Command(mResources.OK, GameCanvas.instance, 88829, num2), TField.INPUT_TYPE_ANY);
				break;
			}
			case 20:
				global::Char.myCharz().cPk = msg.reader().readByte();
				GameScr.info1.addInfo(mResources.PK_NOW + " " + global::Char.myCharz().cPk, 0);
				break;
			}
		}
		catch (Exception ex8)
		{
			Cout.LogError(string.Concat(new object[] { "LOI TAI messageNotMap=== ", msg.command, "  >>", ex8.StackTrace }));
		}
		finally
		{
			if (msg != null)
			{
				msg.cleanup();
			}
		}
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x0003ED74 File Offset: 0x0003CF74
	public void messageNotLogin(Message msg)
	{
		try
		{
			sbyte b = msg.reader().readByte();
			Res.outz("---messageNotLogin : " + b);
			if (b == 2)
			{
				string text = msg.reader().readUTF();
				Res.outz(">>Get CLIENT_INFO");
				ServerListScreen.linkDefault = text;
				mSystem.AddIpTest();
				ServerListScreen.getServerList(ServerListScreen.linkDefault);
				try
				{
					sbyte b2 = msg.reader().readByte();
					Panel.CanNapTien = (int)b2 == 1;
				}
				catch (Exception ex)
				{
				}
				Controller.isGet_CLIENT_INFO = true;
			}
		}
		catch (Exception ex2)
		{
		}
		finally
		{
			if (msg != null)
			{
				msg.cleanup();
			}
		}
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x0003EE50 File Offset: 0x0003D050
	public void messageSubCommand(Message msg)
	{
		try
		{
			GameCanvas.debug("SA12", 2);
			sbyte b = msg.reader().readByte();
			Res.outz("---messageSubCommand : " + b);
			switch (b)
			{
			case 0:
			{
				GameCanvas.debug("SA21", 2);
				RadarScr.list = new MyVector();
				Teleport.vTeleport.removeAllElements();
				GameScr.vCharInMap.removeAllElements();
				GameScr.vItemMap.removeAllElements();
				global::Char.vItemTime.removeAllElements();
				GameScr.loadImg();
				GameScr.currentCharViewInfo = global::Char.myCharz();
				global::Char.myCharz().charID = msg.reader().readInt();
				global::Char.myCharz().ctaskId = (int)msg.reader().readByte();
				global::Char.myCharz().cgender = (int)msg.reader().readByte();
				global::Char.myCharz().head = (int)msg.reader().readShort();
				global::Char.myCharz().cName = msg.reader().readUTF();
				global::Char.myCharz().cPk = msg.reader().readByte();
				global::Char.myCharz().cTypePk = msg.reader().readByte();
				global::Char.myCharz().cPower = msg.reader().readLong();
				global::Char.myCharz().applyCharLevelPercent();
				global::Char.myCharz().eff5BuffHp = (int)msg.reader().readShort();
				global::Char.myCharz().eff5BuffMp = (int)msg.reader().readShort();
				global::Char.myCharz().nClass = GameScr.nClasss[(int)msg.reader().readByte()];
				global::Char.myCharz().vSkill.removeAllElements();
				global::Char.myCharz().vSkillFight.removeAllElements();
				GameScr.gI().dHP = global::Char.myCharz().cHP;
				GameScr.gI().dMP = global::Char.myCharz().cMP;
				sbyte b2 = msg.reader().readByte();
				sbyte b3 = 0;
				while ((int)b3 < (int)b2)
				{
					Skill skill = Skills.get(msg.reader().readShort());
					this.useSkill(skill);
					b3 = (sbyte)((int)b3 + 1);
				}
				GameScr.gI().sortSkill();
				GameScr.gI().loadSkillShortcut();
				global::Char.myCharz().xu = msg.reader().readLong();
				global::Char.myCharz().luongKhoa = msg.reader().readInt();
				global::Char.myCharz().luong = msg.reader().readInt();
				global::Char.myCharz().xuStr = Res.formatNumber(global::Char.myCharz().xu);
				global::Char.myCharz().luongStr = mSystem.numberTostring((long)global::Char.myCharz().luong);
				global::Char.myCharz().luongKhoaStr = mSystem.numberTostring((long)global::Char.myCharz().luongKhoa);
				global::Char.myCharz().arrItemBody = new Item[(int)msg.reader().readByte()];
				try
				{
					global::Char.myCharz().setDefaultPart();
					for (int i = 0; i < global::Char.myCharz().arrItemBody.Length; i++)
					{
						short num = msg.reader().readShort();
						if (num != -1)
						{
							ItemTemplate itemTemplate = ItemTemplates.get(num);
							int num2 = (int)itemTemplate.type;
							global::Char.myCharz().arrItemBody[i] = new Item();
							global::Char.myCharz().arrItemBody[i].template = itemTemplate;
							global::Char.myCharz().arrItemBody[i].quantity = msg.reader().readInt();
							global::Char.myCharz().arrItemBody[i].info = msg.reader().readUTF();
							global::Char.myCharz().arrItemBody[i].content = msg.reader().readUTF();
							int num3 = (int)msg.reader().readUnsignedByte();
							if (num3 != 0)
							{
								global::Char.myCharz().arrItemBody[i].itemOption = new ItemOption[num3];
								for (int j = 0; j < global::Char.myCharz().arrItemBody[i].itemOption.Length; j++)
								{
									ItemOption itemOption = this.readItemOption(msg);
									if (itemOption != null)
									{
										global::Char.myCharz().arrItemBody[i].itemOption[j] = itemOption;
									}
								}
							}
							if (num2 == 0)
							{
								Res.outz("toi day =======================================" + global::Char.myCharz().body);
								global::Char.myCharz().body = (int)global::Char.myCharz().arrItemBody[i].template.part;
							}
							else if (num2 == 1)
							{
								global::Char.myCharz().leg = (int)global::Char.myCharz().arrItemBody[i].template.part;
								Res.outz("toi day =======================================" + global::Char.myCharz().leg);
							}
						}
					}
				}
				catch (Exception ex)
				{
				}
				global::Char.myCharz().arrItemBag = new Item[(int)msg.reader().readByte()];
				GameScr.hpPotion = 0;
				GameScr.isudungCapsun4 = false;
				GameScr.isudungCapsun3 = false;
				for (int k = 0; k < global::Char.myCharz().arrItemBag.Length; k++)
				{
					short num4 = msg.reader().readShort();
					if (num4 != -1)
					{
						global::Char.myCharz().arrItemBag[k] = new Item();
						global::Char.myCharz().arrItemBag[k].template = ItemTemplates.get(num4);
						global::Char.myCharz().arrItemBag[k].quantity = msg.reader().readInt();
						global::Char.myCharz().arrItemBag[k].info = msg.reader().readUTF();
						global::Char.myCharz().arrItemBag[k].content = msg.reader().readUTF();
						global::Char.myCharz().arrItemBag[k].indexUI = k;
						sbyte b4 = msg.reader().readByte();
						if ((int)b4 != 0)
						{
							global::Char.myCharz().arrItemBag[k].itemOption = new ItemOption[(int)b4];
							for (int l = 0; l < global::Char.myCharz().arrItemBag[k].itemOption.Length; l++)
							{
								ItemOption itemOption2 = this.readItemOption(msg);
								if (itemOption2 != null)
								{
									global::Char.myCharz().arrItemBag[k].itemOption[l] = itemOption2;
									global::Char.myCharz().arrItemBag[k].getCompare();
								}
							}
						}
						if ((int)global::Char.myCharz().arrItemBag[k].template.type == 6)
						{
							GameScr.hpPotion += global::Char.myCharz().arrItemBag[k].quantity;
						}
						if (num4 == 194)
						{
							GameScr.isudungCapsun4 = global::Char.myCharz().arrItemBag[k].quantity > 0;
						}
						else if (num4 == 193 && !GameScr.isudungCapsun4)
						{
							GameScr.isudungCapsun3 = global::Char.myCharz().arrItemBag[k].quantity > 0;
						}
					}
				}
				global::Char.myCharz().arrItemBox = new Item[(int)msg.reader().readByte()];
				GameCanvas.panel.hasUse = 0;
				for (int m = 0; m < global::Char.myCharz().arrItemBox.Length; m++)
				{
					short num5 = msg.reader().readShort();
					if (num5 != -1)
					{
						global::Char.myCharz().arrItemBox[m] = new Item();
						global::Char.myCharz().arrItemBox[m].template = ItemTemplates.get(num5);
						global::Char.myCharz().arrItemBox[m].quantity = msg.reader().readInt();
						global::Char.myCharz().arrItemBox[m].info = msg.reader().readUTF();
						global::Char.myCharz().arrItemBox[m].content = msg.reader().readUTF();
						global::Char.myCharz().arrItemBox[m].itemOption = new ItemOption[(int)msg.reader().readByte()];
						for (int n = 0; n < global::Char.myCharz().arrItemBox[m].itemOption.Length; n++)
						{
							ItemOption itemOption3 = this.readItemOption(msg);
							if (itemOption3 != null)
							{
								global::Char.myCharz().arrItemBox[m].itemOption[n] = itemOption3;
								global::Char.myCharz().arrItemBox[m].getCompare();
							}
						}
						GameCanvas.panel.hasUse++;
					}
				}
				global::Char.myCharz().statusMe = 4;
				int num6 = Rms.loadRMSInt(global::Char.myCharz().cName + "vci");
				if (num6 < 1)
				{
					GameScr.isViewClanInvite = false;
				}
				else
				{
					GameScr.isViewClanInvite = true;
				}
				short num7 = msg.reader().readShort();
				global::Char.idHead = new short[(int)num7];
				global::Char.idAvatar = new short[(int)num7];
				for (int num8 = 0; num8 < (int)num7; num8++)
				{
					global::Char.idHead[num8] = msg.reader().readShort();
					global::Char.idAvatar[num8] = msg.reader().readShort();
				}
				for (int num9 = 0; num9 < GameScr.info1.charId.Length; num9++)
				{
					GameScr.info1.charId[num9] = new int[3];
				}
				GameScr.info1.charId[global::Char.myCharz().cgender][0] = (int)msg.reader().readShort();
				GameScr.info1.charId[global::Char.myCharz().cgender][1] = (int)msg.reader().readShort();
				GameScr.info1.charId[global::Char.myCharz().cgender][2] = (int)msg.reader().readShort();
				global::Char.myCharz().isNhapThe = (int)msg.reader().readByte() == 1;
				Res.outz("NHAP THE= " + global::Char.myCharz().isNhapThe);
				GameScr.deltaTime = mSystem.currentTimeMillis() - (long)msg.reader().readInt() * 1000L;
				GameScr.isNewMember = msg.reader().readByte();
				Service.gI().updateCaption((sbyte)global::Char.myCharz().cgender);
				Service.gI().androidPack();
				try
				{
					global::Char.myCharz().idAuraEff = msg.reader().readShort();
					global::Char.myCharz().idEff_Set_Item = (short)msg.reader().readSByte();
					global::Char.myCharz().idHat = msg.reader().readShort();
				}
				catch (Exception ex2)
				{
				}
				break;
			}
			case 1:
				GameCanvas.debug("SA13", 2);
				global::Char.myCharz().nClass = GameScr.nClasss[(int)msg.reader().readByte()];
				global::Char.myCharz().cTiemNang = msg.reader().readLong();
				global::Char.myCharz().vSkill.removeAllElements();
				global::Char.myCharz().vSkillFight.removeAllElements();
				global::Char.myCharz().myskill = null;
				break;
			case 2:
			{
				GameCanvas.debug("SA14", 2);
				if (global::Char.myCharz().statusMe != 14 && global::Char.myCharz().statusMe != 5)
				{
					global::Char.myCharz().cHP = global::Char.myCharz().cHPFull;
					global::Char.myCharz().cMP = global::Char.myCharz().cMPFull;
					Cout.LogError2(" ME_LOAD_SKILL");
				}
				global::Char.myCharz().vSkill.removeAllElements();
				global::Char.myCharz().vSkillFight.removeAllElements();
				sbyte b2 = msg.reader().readByte();
				sbyte b5 = 0;
				while ((int)b5 < (int)b2)
				{
					short num10 = msg.reader().readShort();
					Skill skill2 = Skills.get(num10);
					this.useSkill(skill2);
					b5 = (sbyte)((int)b5 + 1);
				}
				GameScr.gI().sortSkill();
				if (GameScr.isPaintInfoMe)
				{
					GameScr.indexRow = -1;
					GameScr.gI().left = (GameScr.gI().center = null);
				}
				break;
			}
			default:
				switch (b)
				{
				case 61:
				{
					string text = msg.reader().readUTF();
					sbyte[] array = new sbyte[msg.reader().readInt()];
					msg.reader().read(ref array);
					if (array.Length == 0)
					{
						array = null;
					}
					if (text.Equals("KSkill"))
					{
						GameScr.gI().onKSkill(array);
					}
					else if (text.Equals("OSkill"))
					{
						GameScr.gI().onOSkill(array);
					}
					else if (text.Equals("CSkill"))
					{
						GameScr.gI().onCSkill(array);
					}
					break;
				}
				case 62:
					Res.outz("ME UPDATE SKILL");
					this.read_UpdateSkill(msg);
					break;
				case 63:
				{
					sbyte b6 = msg.reader().readByte();
					if ((int)b6 > 0)
					{
						GameCanvas.panel.vPlayerMenu_id.removeAllElements();
						InfoDlg.showWait();
						MyVector vPlayerMenu = GameCanvas.panel.vPlayerMenu;
						for (int num11 = 0; num11 < (int)b6; num11++)
						{
							string text2 = msg.reader().readUTF();
							string text3 = msg.reader().readUTF();
							short num12 = msg.reader().readShort();
							GameCanvas.panel.vPlayerMenu_id.addElement(num12 + string.Empty);
							global::Char.myCharz().charFocus.menuSelect = (int)num12;
							vPlayerMenu.addElement(new Command(text2, 11115, global::Char.myCharz().charFocus)
							{
								caption2 = text3
							});
						}
						InfoDlg.hide();
						GameCanvas.panel.setTabPlayerMenu();
					}
					break;
				}
				}
				break;
			case 4:
				GameCanvas.debug("SA23", 2);
				global::Char.myCharz().xu = msg.reader().readLong();
				global::Char.myCharz().luong = msg.reader().readInt();
				global::Char.myCharz().cHP = msg.reader().readLong();
				global::Char.myCharz().cMP = msg.reader().readLong();
				global::Char.myCharz().luongKhoa = msg.reader().readInt();
				global::Char.myCharz().xuStr = Res.formatNumber2(global::Char.myCharz().xu);
				global::Char.myCharz().luongStr = mSystem.numberTostring((long)global::Char.myCharz().luong);
				global::Char.myCharz().luongKhoaStr = mSystem.numberTostring((long)global::Char.myCharz().luongKhoa);
				break;
			case 5:
			{
				GameCanvas.debug("SA24", 2);
				long cHP = global::Char.myCharz().cHP;
				global::Char.myCharz().cHP = msg.reader().readLong();
				if (global::Char.myCharz().cHP > cHP && (int)global::Char.myCharz().cTypePk != 4)
				{
					GameScr.startFlyText(string.Concat(new object[]
					{
						"+",
						global::Char.myCharz().cHP - cHP,
						" ",
						mResources.HP
					}), global::Char.myCharz().cx, global::Char.myCharz().cy - global::Char.myCharz().ch - 20, 0, -1, mFont.HP);
					SoundMn.gI().HP_MPup();
					if (global::Char.myCharz().petFollow != null && global::Char.myCharz().petFollow.smallID == 5003)
					{
						MonsterDart.addMonsterDart(global::Char.myCharz().petFollow.cmx + ((global::Char.myCharz().petFollow.dir != 1) ? (-10) : 10), global::Char.myCharz().petFollow.cmy + 10, true, -1L, -1L, global::Char.myCharz(), 29);
					}
				}
				if (global::Char.myCharz().cHP < cHP)
				{
					GameScr.startFlyText(string.Concat(new object[]
					{
						"-",
						cHP - global::Char.myCharz().cHP,
						" ",
						mResources.HP
					}), global::Char.myCharz().cx, global::Char.myCharz().cy - global::Char.myCharz().ch - 20, 0, -1, mFont.HP);
				}
				GameScr.gI().dHP = global::Char.myCharz().cHP;
				if (!GameScr.isPaintInfoMe)
				{
				}
				break;
			}
			case 6:
				GameCanvas.debug("SA25", 2);
				if (global::Char.myCharz().statusMe != 14 && global::Char.myCharz().statusMe != 5)
				{
					long cMP = global::Char.myCharz().cMP;
					global::Char.myCharz().cMP = msg.reader().readLong();
					if (global::Char.myCharz().cMP > cMP)
					{
						GameScr.startFlyText(string.Concat(new object[]
						{
							"+",
							global::Char.myCharz().cMP - cMP,
							" ",
							mResources.KI
						}), global::Char.myCharz().cx, global::Char.myCharz().cy - global::Char.myCharz().ch - 23, 0, -2, mFont.MP);
						SoundMn.gI().HP_MPup();
						if (global::Char.myCharz().petFollow != null && global::Char.myCharz().petFollow.smallID == 5001)
						{
							MonsterDart.addMonsterDart(global::Char.myCharz().petFollow.cmx + ((global::Char.myCharz().petFollow.dir != 1) ? (-10) : 10), global::Char.myCharz().petFollow.cmy + 10, true, -1L, -1L, global::Char.myCharz(), 29);
						}
					}
					if (global::Char.myCharz().cMP < cMP)
					{
						GameScr.startFlyText(string.Concat(new object[]
						{
							"-",
							cMP - global::Char.myCharz().cMP,
							" ",
							mResources.KI
						}), global::Char.myCharz().cx, global::Char.myCharz().cy - global::Char.myCharz().ch - 23, 0, -2, mFont.MP);
					}
					Res.outz("curr MP= " + global::Char.myCharz().cMP);
					GameScr.gI().dMP = global::Char.myCharz().cMP;
					if (!GameScr.isPaintInfoMe)
					{
					}
				}
				break;
			case 7:
			{
				global::Char @char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char != null)
				{
					@char.clanID = msg.reader().readInt();
					if (@char.clanID == -2)
					{
						@char.isCopy = true;
					}
					this.readCharInfo(@char, msg);
					try
					{
						@char.idAuraEff = msg.reader().readShort();
						@char.idEff_Set_Item = (short)msg.reader().readSByte();
						@char.idHat = msg.reader().readShort();
						if (@char.bag >= 201)
						{
							@char.addEffChar(new Effect(@char.bag, @char, 2, -1, 10, 1)
							{
								typeEff = 5
							});
						}
						else
						{
							@char.removeEffChar(0, 201);
						}
					}
					catch (Exception ex3)
					{
					}
				}
				break;
			}
			case 8:
			{
				GameCanvas.debug("SA26", 2);
				global::Char @char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char != null)
				{
					@char.cspeed = (int)msg.reader().readByte();
				}
				break;
			}
			case 9:
			{
				GameCanvas.debug("SA27", 2);
				global::Char @char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char != null)
				{
					@char.cHP = msg.reader().readLong();
					@char.cHPFull = msg.reader().readLong();
				}
				break;
			}
			case 10:
			{
				GameCanvas.debug("SA28", 2);
				global::Char @char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char != null)
				{
					@char.cHP = msg.reader().readLong();
					@char.cHPFull = msg.reader().readLong();
					@char.eff5BuffHp = (int)msg.reader().readShort();
					@char.eff5BuffMp = (int)msg.reader().readShort();
					@char.wp = (int)msg.reader().readShort();
					if (@char.wp == -1)
					{
						@char.setDefaultWeapon();
					}
				}
				break;
			}
			case 11:
			{
				GameCanvas.debug("SA29", 2);
				global::Char @char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char != null)
				{
					@char.cHP = msg.reader().readLong();
					@char.cHPFull = msg.reader().readLong();
					@char.eff5BuffHp = (int)msg.reader().readShort();
					@char.eff5BuffMp = (int)msg.reader().readShort();
					@char.body = (int)msg.reader().readShort();
					if (@char.body == -1)
					{
						@char.setDefaultBody();
					}
				}
				break;
			}
			case 12:
			{
				GameCanvas.debug("SA30", 2);
				global::Char @char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char != null)
				{
					@char.cHP = msg.reader().readLong();
					@char.cHPFull = msg.reader().readLong();
					@char.eff5BuffHp = (int)msg.reader().readShort();
					@char.eff5BuffMp = (int)msg.reader().readShort();
					@char.leg = (int)msg.reader().readShort();
					if (@char.leg == -1)
					{
						@char.setDefaultLeg();
					}
				}
				break;
			}
			case 13:
			{
				GameCanvas.debug("SA31", 2);
				int num13 = msg.reader().readInt();
				global::Char @char;
				if (num13 == global::Char.myCharz().charID)
				{
					@char = global::Char.myCharz();
				}
				else
				{
					@char = GameScr.findCharInMap(num13);
				}
				if (@char != null)
				{
					@char.cHP = msg.reader().readLong();
					@char.cHPFull = msg.reader().readLong();
					@char.eff5BuffHp = (int)msg.reader().readShort();
					@char.eff5BuffMp = (int)msg.reader().readShort();
				}
				break;
			}
			case 14:
			{
				GameCanvas.debug("SA32", 2);
				global::Char @char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char != null)
				{
					@char.cHP = msg.reader().readLong();
					sbyte b7 = msg.reader().readByte();
					Res.outz("player load hp type= " + b7);
					if ((int)b7 == 1)
					{
						ServerEffect.addServerEffect(11, @char, 5);
						ServerEffect.addServerEffect(104, @char, 4);
					}
					if ((int)b7 == 2)
					{
						@char.doInjure();
					}
					try
					{
						@char.cHPFull = msg.reader().readLong();
					}
					catch (Exception ex4)
					{
					}
				}
				break;
			}
			case 15:
			{
				GameCanvas.debug("SA33", 2);
				global::Char @char = GameScr.findCharInMap(msg.reader().readInt());
				if (@char != null)
				{
					@char.cHP = msg.reader().readLong();
					@char.cHPFull = msg.reader().readLong();
					@char.cx = (int)msg.reader().readShort();
					@char.cy = (int)msg.reader().readShort();
					@char.statusMe = 1;
					@char.cp3 = 3;
					ServerEffect.addServerEffect(109, @char, 2);
				}
				break;
			}
			case 19:
				GameCanvas.debug("SA17", 2);
				global::Char.myCharz().boxSort();
				break;
			case 21:
			{
				GameCanvas.debug("SA19", 2);
				int num14 = msg.reader().readInt();
				global::Char.myCharz().xuInBox -= num14;
				global::Char.myCharz().xu += (long)num14;
				global::Char.myCharz().xuStr = mSystem.numberTostring(global::Char.myCharz().xu);
				break;
			}
			case 23:
			{
				short num15 = msg.reader().readShort();
				Skill skill3 = Skills.get(num15);
				this.useSkill(skill3);
				if (num15 != 0 && num15 != 14 && num15 != 28)
				{
					GameScr.info1.addInfo(mResources.LEARN_SKILL + " " + skill3.template.name, 0);
				}
				break;
			}
			case 35:
			{
				GameCanvas.debug("SY3", 2);
				int num16 = msg.reader().readInt();
				Res.outz("CID = " + num16);
				if (TileMap.mapID == 130)
				{
					GameScr.gI().starVS();
				}
				if (num16 == global::Char.myCharz().charID)
				{
					global::Char.myCharz().cTypePk = msg.reader().readByte();
					if (GameScr.gI().isVS() && (int)global::Char.myCharz().cTypePk != 0)
					{
						GameScr.gI().starVS();
					}
					Res.outz("type pk= " + global::Char.myCharz().cTypePk);
					global::Char.myCharz().npcFocus = null;
					if (!GameScr.gI().isMeCanAttackMob(global::Char.myCharz().mobFocus))
					{
						global::Char.myCharz().mobFocus = null;
					}
					global::Char.myCharz().itemFocus = null;
				}
				else
				{
					global::Char @char = GameScr.findCharInMap(num16);
					if (@char != null)
					{
						Res.outz("type pk= " + @char.cTypePk);
						@char.cTypePk = msg.reader().readByte();
						if (@char.isAttacPlayerStatus())
						{
							global::Char.myCharz().charFocus = @char;
						}
					}
				}
				for (int num17 = 0; num17 < GameScr.vCharInMap.size(); num17++)
				{
					global::Char char2 = GameScr.findCharInMap(num17);
					if (char2 != null && (int)char2.cTypePk != 0 && (int)char2.cTypePk == (int)global::Char.myCharz().cTypePk)
					{
						if (!global::Char.myCharz().mobFocus.isMobMe)
						{
							global::Char.myCharz().mobFocus = null;
						}
						global::Char.myCharz().npcFocus = null;
						global::Char.myCharz().itemFocus = null;
						break;
					}
				}
				Res.outz("update type pk= ");
				break;
			}
			}
		}
		catch (Exception ex5)
		{
			Cout.println("Loi tai Sub : " + ex5.ToString());
		}
		finally
		{
			if (msg != null)
			{
				msg.cleanup();
			}
		}
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x00040988 File Offset: 0x0003EB88
	private void useSkill(Skill skill)
	{
		if (global::Char.myCharz().myskill == null)
		{
			global::Char.myCharz().myskill = skill;
		}
		else if (skill.template.Equals(global::Char.myCharz().myskill.template))
		{
			global::Char.myCharz().myskill = skill;
		}
		global::Char.myCharz().vSkill.addElement(skill);
		if ((skill.template.type == 1 || skill.template.type == 4 || skill.template.type == 2 || skill.template.type == 3) && (skill.template.maxPoint == 0 || (skill.template.maxPoint > 0 && skill.point > 0)))
		{
			if ((int)skill.template.id == global::Char.myCharz().skillTemplateId)
			{
				Service.gI().selectSkill(global::Char.myCharz().skillTemplateId);
			}
			global::Char.myCharz().vSkillFight.addElement(skill);
		}
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x00040AA0 File Offset: 0x0003ECA0
	public bool readCharInfo(global::Char c, Message msg)
	{
		try
		{
			c.clevel = (int)msg.reader().readByte();
			c.isInvisiblez = msg.reader().readBoolean();
			c.cTypePk = msg.reader().readByte();
			Res.outz(string.Concat(new object[] { "ADD TYPE PK= ", c.cTypePk, " to player ", c.charID, " @@ ", c.cName }));
			c.nClass = GameScr.nClasss[(int)msg.reader().readByte()];
			c.cgender = (int)msg.reader().readByte();
			c.head = (int)msg.reader().readShort();
			c.cName = msg.reader().readUTF();
			c.cHP = msg.reader().readLong();
			c.dHP = c.cHP;
			if (c.cHP == 0L)
			{
				c.statusMe = 14;
			}
			c.cHPFull = msg.reader().readLong();
			if (c.cy >= TileMap.pxh - 100)
			{
				c.isFlyUp = true;
			}
			c.body = (int)msg.reader().readShort();
			c.leg = (int)msg.reader().readShort();
			c.bag = (int)msg.reader().readShort();
			Res.outz(string.Concat(new object[] { " body= ", c.body, " leg= ", c.leg, " bag=", c.bag, "BAG ==", c.bag, "*********************************" }));
			c.isShadown = true;
			sbyte b = msg.reader().readByte();
			if (c.wp == -1)
			{
				c.setDefaultWeapon();
			}
			if (c.body == -1)
			{
				c.setDefaultBody();
			}
			if (c.leg == -1)
			{
				c.setDefaultLeg();
			}
			c.cx = (int)msg.reader().readShort();
			c.cy = (int)msg.reader().readShort();
			c.xSd = c.cx;
			c.ySd = c.cy;
			c.eff5BuffHp = (int)msg.reader().readShort();
			c.eff5BuffMp = (int)msg.reader().readShort();
			int num = (int)msg.reader().readByte();
			for (int i = 0; i < num; i++)
			{
				EffectChar effectChar = new EffectChar((short)msg.reader().readByte(), msg.reader().readInt(), msg.reader().readInt(), msg.reader().readShort());
				c.vEff.addElement(effectChar);
				if ((int)effectChar.template.type == 12 || (int)effectChar.template.type == 11)
				{
					c.isInvisiblez = true;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ex.StackTrace.ToString();
		}
		return false;
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x00040DE8 File Offset: 0x0003EFE8
	private void readGetImgByName(Message msg)
	{
		try
		{
			string text = msg.reader().readUTF();
			sbyte b = msg.reader().readByte();
			sbyte[] array = NinjaUtil.readByteArray(msg);
			Image image = this.createImage(array);
			ImgByName.SetImage(text, image, b);
			if (array != null)
			{
			}
		}
		catch (Exception ex)
		{
		}
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x00040E48 File Offset: 0x0003F048
	private void createItemNew(myReader d)
	{
		try
		{
			this.loadItemNew(d, -1, true);
		}
		catch (Exception ex)
		{
		}
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x00040E7C File Offset: 0x0003F07C
	private void loadItemNew(myReader d, sbyte type, bool isSave)
	{
		try
		{
			d.mark(1000000);
			GameScr.vcItem = d.readByte();
			type = d.readByte();
			if ((int)type == 0)
			{
				GameScr.gI().iOptionTemplates = new ItemOptionTemplate[(int)d.readShort()];
				for (int i = 0; i < GameScr.gI().iOptionTemplates.Length; i++)
				{
					GameScr.gI().iOptionTemplates[i] = new ItemOptionTemplate();
					GameScr.gI().iOptionTemplates[i].id = i;
					GameScr.gI().iOptionTemplates[i].name = d.readUTF();
					GameScr.gI().iOptionTemplates[i].type = (int)d.readByte();
				}
				if (isSave)
				{
					d.reset();
					sbyte[] array = new sbyte[d.available()];
					d.readFully(ref array);
					Rms.saveRMS("NRitem0", array);
				}
			}
			else if ((int)type == 1)
			{
				ItemTemplates.itemTemplates.clear();
				int num = (int)d.readShort();
				for (int j = 0; j < num; j++)
				{
					ItemTemplate itemTemplate = new ItemTemplate((short)j, d.readByte(), d.readByte(), d.readUTF(), d.readUTF(), d.readByte(), d.readInt(), d.readShort(), d.readShort(), d.readBoolean());
					ItemTemplates.add(itemTemplate);
				}
				if (isSave)
				{
					d.reset();
					sbyte[] array2 = new sbyte[d.available()];
					d.readFully(ref array2);
					Rms.saveRMS("NRitem1", array2);
					sbyte[] array3 = new sbyte[] { GameScr.vcItem };
					Rms.saveRMS("NRitemVersion", array3);
				}
			}
			else if ((int)type != 2)
			{
				if ((int)type == 100)
				{
					global::Char.Arr_Head_2Fr = this.readArrHead(d);
					if (isSave)
					{
						d.reset();
						sbyte[] array4 = new sbyte[d.available()];
						d.readFully(ref array4);
						Rms.saveRMS("NRitem100", array4);
					}
				}
				else if ((int)type == 101)
				{
					try
					{
						int num2 = (int)d.readShort();
						global::Char.Arr_Head_FlyMove = new short[num2];
						for (int k = 0; k < num2; k++)
						{
							short num3 = d.readShort();
							global::Char.Arr_Head_FlyMove[k] = num3;
						}
						if (isSave)
						{
							d.reset();
							sbyte[] array5 = new sbyte[d.available()];
							d.readFully(ref array5);
							Rms.saveRMS("NRitem101", array5);
						}
					}
					catch (Exception ex)
					{
						global::Char.Arr_Head_FlyMove = new short[0];
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ex2.ToString();
		}
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x00041148 File Offset: 0x0003F348
	private void readFrameBoss(Message msg, int mobTemplateId)
	{
		try
		{
			int num = (int)msg.reader().readByte();
			int[][] array = new int[num][];
			for (int i = 0; i < num; i++)
			{
				int num2 = (int)msg.reader().readByte();
				array[i] = new int[num2];
				for (int j = 0; j < num2; j++)
				{
					array[i][j] = (int)msg.reader().readByte();
				}
			}
			Controller.frameHT_NEWBOSS.put(mobTemplateId + string.Empty, array);
		}
		catch (Exception ex)
		{
		}
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x000411F0 File Offset: 0x0003F3F0
	private int[][] readArrHead(myReader d)
	{
		int[][] array = new int[][] { new int[] { 542, 543 } };
		try
		{
			int num = (int)d.readShort();
			array = new int[num][];
			for (int i = 0; i < array.Length; i++)
			{
				int num2 = (int)d.readByte();
				array[i] = new int[num2];
				for (int j = 0; j < num2; j++)
				{
					array[i][j] = (int)d.readShort();
				}
			}
		}
		catch (Exception ex)
		{
		}
		return array;
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x00041290 File Offset: 0x0003F490
	public void phuban_Info(Message msg)
	{
		try
		{
			sbyte b = msg.reader().readByte();
			if ((int)b == 0)
			{
				this.readPhuBan_CHIENTRUONGNAMEK(msg, (int)b);
			}
		}
		catch (Exception ex)
		{
		}
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x000412D4 File Offset: 0x0003F4D4
	private void readPhuBan_CHIENTRUONGNAMEK(Message msg, int type_PB)
	{
		try
		{
			sbyte b = msg.reader().readByte();
			if ((int)b == 0)
			{
				short num = msg.reader().readShort();
				string text = msg.reader().readUTF();
				string text2 = msg.reader().readUTF();
				int num2 = msg.reader().readInt();
				short num3 = msg.reader().readShort();
				int num4 = (int)msg.reader().readByte();
				GameScr.phuban_Info = new InfoPhuBan(type_PB, num, text, text2, num2, num3);
				GameScr.phuban_Info.maxLife = num4;
				GameScr.phuban_Info.updateLife(type_PB, 0, 0);
			}
			else if ((int)b == 1)
			{
				int num5 = msg.reader().readInt();
				int num6 = msg.reader().readInt();
				if (GameScr.phuban_Info != null)
				{
					GameScr.phuban_Info.updatePoint(type_PB, num5, num6);
				}
			}
			else if ((int)b == 2)
			{
				sbyte b2 = msg.reader().readByte();
				short num7 = 0;
				if ((int)b2 == 1)
				{
					num7 = 1;
				}
				else if ((int)b2 == 2)
				{
					num7 = 2;
				}
				short num8 = -1;
				GameScr.phuban_Info = null;
				GameScr.addEffectEnd((int)num7, (int)num8, 0, GameCanvas.hw, GameCanvas.hh, 0, 0, -1, null);
			}
			else if ((int)b == 5)
			{
				short num9 = msg.reader().readShort();
				if (GameScr.phuban_Info != null)
				{
					GameScr.phuban_Info.updateTime(type_PB, num9);
				}
			}
			else if ((int)b == 4)
			{
				int num10 = (int)msg.reader().readByte();
				int num11 = (int)msg.reader().readByte();
				if (GameScr.phuban_Info != null)
				{
					GameScr.phuban_Info.updateLife(type_PB, num10, num11);
				}
			}
		}
		catch (Exception ex)
		{
		}
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x000414A8 File Offset: 0x0003F6A8
	public void read_cmdExtra(Message msg)
	{
		try
		{
			sbyte b = msg.reader().readByte();
			mSystem.println(">>---read_cmdExtra-sub:" + b);
			if ((int)b == 0)
			{
				short num = msg.reader().readShort();
				global::Char.myCharz().idHat = num;
				SoundMn.gI().getStrOption();
			}
			else if ((int)b == 2)
			{
				int num2 = msg.reader().readInt();
				sbyte b2 = msg.reader().readByte();
				short num3 = msg.reader().readShort();
				string text = num3 + "," + b2;
				MainImage imagePath = ImgByName.getImagePath("banner_" + num3, ImgByName.hashImagePath);
				GameCanvas.danhHieu.put(num2 + string.Empty, text);
			}
			else if ((int)b == 3)
			{
				short num4 = msg.reader().readShort();
				SmallImage.createImage((int)num4);
				BackgroudEffect.id_water1 = num4;
			}
			else if ((int)b == 4)
			{
				string text2 = msg.reader().readUTF();
				GameCanvas.messageServer.addElement(text2);
			}
			else if ((int)b == 5)
			{
				string text3 = "\n|ChienTruong|Log: ";
				sbyte b3 = msg.reader().readByte();
				if ((int)b3 == 0)
				{
					GameScr.nCT_team = msg.reader().readUTF();
					GameScr.nCT_TeamA = (GameScr.nCT_TeamB = (int)msg.reader().readByte());
					GameScr.nCT_nBoyBaller = GameScr.nCT_TeamA * 2;
					GameScr.isPaint_CT = false;
					string text4 = text3;
					text3 = string.Concat(new object[]
					{
						text4,
						"\tsub    0|  nCT_team= ",
						GameScr.nCT_team,
						"|nCT_TeamA =",
						GameScr.nCT_TeamA,
						"  isPaint_CT=false \n"
					});
				}
				else if ((int)b3 == 1)
				{
					int num5 = msg.reader().readInt();
					sbyte b4 = msg.reader().readByte();
					GameScr.nCT_floor = b4;
					GameScr.nCT_timeBallte = (long)(num5 * 1000) + mSystem.currentTimeMillis();
					GameScr.isPaint_CT = true;
					string text4 = text3;
					text3 = string.Concat(new object[] { text4, "\tsub    1 floor= ", b4, "|timeBallte= ", num5, "isPaint_CT=true \n" });
				}
				else if ((int)b3 == 2)
				{
					GameScr.nCT_TeamA = (int)msg.reader().readByte();
					GameScr.nCT_TeamB = (int)msg.reader().readByte();
					GameScr.res_CT.removeAllElements();
					sbyte b5 = msg.reader().readByte();
					for (int i = 0; i < (int)b5; i++)
					{
						string text5 = string.Empty;
						text5 = text5 + msg.reader().readByte() + "|";
						text5 = text5 + msg.reader().readUTF() + "|";
						text5 = text5 + msg.reader().readShort() + "|";
						text5 += msg.reader().readInt();
						GameScr.res_CT.addElement(text5);
					}
					string text4 = text3;
					text3 = string.Concat(new object[]
					{
						text4,
						"\tsub   2|  A= ",
						GameScr.nCT_TeamA,
						"|B =",
						GameScr.nCT_TeamB,
						"  isPaint_CT=true \n"
					});
				}
				else if ((int)b3 == 3)
				{
					Service.gI().sendCT_ready(b, b3);
					GameScr.nCT_floor = 0;
					GameScr.nCT_timeBallte = 0L;
					GameScr.isPaint_CT = false;
					text3 += "\tsub    3|  isPaint_CT=false \n";
				}
				else if ((int)b3 == 4)
				{
					GameScr.nUSER_CT = (int)msg.reader().readByte();
					GameScr.nUSER_MAX_CT = (int)msg.reader().readByte();
				}
				text3 += "END LOG CT.";
				Res.err(text3);
			}
			else
			{
				this.readExtra(b, msg);
			}
		}
		catch (Exception ex)
		{
		}
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x000418E8 File Offset: 0x0003FAE8
	public void read_UpdateSkill(Message msg)
	{
		try
		{
			short num = msg.reader().readShort();
			sbyte b = -1;
			try
			{
				b = msg.reader().readSByte();
			}
			catch (Exception ex)
			{
			}
			if ((int)b == 0)
			{
				short num2 = msg.reader().readShort();
				for (int i = 0; i < global::Char.myCharz().vSkill.size(); i++)
				{
					Skill skill = (Skill)global::Char.myCharz().vSkill.elementAt(i);
					if (skill.skillId == num)
					{
						skill.curExp = num2;
						break;
					}
				}
			}
			else if ((int)b == 1)
			{
				sbyte b2 = msg.reader().readByte();
				for (int j = 0; j < global::Char.myCharz().vSkill.size(); j++)
				{
					Skill skill2 = (Skill)global::Char.myCharz().vSkill.elementAt(j);
					if (skill2.skillId == num)
					{
						for (int k = 0; k < 20; k++)
						{
							string text = string.Concat(new object[]
							{
								"Skills_",
								skill2.template.id,
								"_",
								b2,
								"_",
								k
							});
							MainImage imagePath = ImgByName.getImagePath(text, ImgByName.hashImagePath);
						}
						break;
					}
				}
			}
			else if ((int)b == -1)
			{
				Skill skill3 = Skills.get(num);
				for (int l = 0; l < global::Char.myCharz().vSkill.size(); l++)
				{
					Skill skill4 = (Skill)global::Char.myCharz().vSkill.elementAt(l);
					if ((int)skill4.template.id == (int)skill3.template.id)
					{
						global::Char.myCharz().vSkill.setElementAt(skill3, l);
						break;
					}
				}
				for (int m = 0; m < global::Char.myCharz().vSkillFight.size(); m++)
				{
					Skill skill5 = (Skill)global::Char.myCharz().vSkillFight.elementAt(m);
					if ((int)skill5.template.id == (int)skill3.template.id)
					{
						global::Char.myCharz().vSkillFight.setElementAt(skill3, m);
						break;
					}
				}
				for (int n = 0; n < GameScr.onScreenSkill.Length; n++)
				{
					if (GameScr.onScreenSkill[n] != null && (int)GameScr.onScreenSkill[n].template.id == (int)skill3.template.id)
					{
						GameScr.onScreenSkill[n] = skill3;
						break;
					}
				}
				for (int num3 = 0; num3 < GameScr.keySkill.Length; num3++)
				{
					if (GameScr.keySkill[num3] != null && (int)GameScr.keySkill[num3].template.id == (int)skill3.template.id)
					{
						GameScr.keySkill[num3] = skill3;
						break;
					}
				}
				if ((int)global::Char.myCharz().myskill.template.id == (int)skill3.template.id)
				{
					global::Char.myCharz().myskill = skill3;
				}
				GameScr.info1.addInfo(string.Concat(new object[]
				{
					mResources.hasJustUpgrade1,
					skill3.template.name,
					mResources.hasJustUpgrade2,
					skill3.point
				}), 0);
			}
		}
		catch (Exception ex2)
		{
		}
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x00041CCC File Offset: 0x0003FECC
	public void readExtra(sbyte sub, Message msg)
	{
		try
		{
			if ((int)sub == 127)
			{
				GameCanvas.endDlg();
				try
				{
					string text = msg.reader().readUTF();
					ServerListScreen.linkDefault = text;
					mSystem.AddIpTest();
					ServerListScreen.getServerList(ServerListScreen.linkDefault);
					Res.outz(">>>>read.isEXTRA_LINK " + text);
					sbyte b = msg.reader().readByte();
					if ((int)b > 0)
					{
						ServerListScreen.typeClass = new sbyte[(int)b];
						ServerListScreen.listChar = new global::Char[(int)b];
						for (int i = 0; i < (int)b; i++)
						{
							ServerListScreen.typeClass[i] = msg.reader().readByte();
							Res.outz(ServerListScreen.nameServer[i] + ">>>>read.isEXTRA_LINK  typeClass: " + ServerListScreen.typeClass[i]);
							if ((int)ServerListScreen.typeClass[i] > -1)
							{
								ServerListScreen.isHaveChar = true;
								ServerListScreen.listChar[i] = new global::Char();
								ServerListScreen.listChar[i].cgender = (int)ServerListScreen.typeClass[i];
								ServerListScreen.listChar[i].head = (int)msg.reader().readShort();
								ServerListScreen.listChar[i].body = (int)msg.reader().readShort();
								ServerListScreen.listChar[i].leg = (int)msg.reader().readShort();
								ServerListScreen.listChar[i].bag = (int)msg.reader().readShort();
								ServerListScreen.listChar[i].cName = msg.reader().readUTF();
							}
						}
					}
				}
				catch (Exception)
				{
				}
				Controller.isEXTRA_LINK = true;
				ServerListScreen.saveRMS_ExtraLink();
				ServerListScreen.isWait = false;
				global::Char.isLoadingMap = false;
				LoginScr.isContinueToLogin = false;
				ServerListScreen.waitToLogin = false;
				bool flag = false;
				bool flag2 = false;
				try
				{
					if (!Rms.loadRMSString("acc").Equals(string.Empty))
					{
						flag = true;
					}
					if (!Rms.loadRMSString("userAo" + ServerListScreen.ipSelect).Equals(string.Empty))
					{
						flag2 = true;
					}
				}
				catch (Exception)
				{
				}
				if (!ServerListScreen.isHaveChar && !flag && !flag2)
				{
					GameCanvas.serverScreen.Login_New();
				}
				else if (Rms.loadRMSInt(ServerListScreen.RMS_svselect) == -1)
				{
					ServerScr.isShowSv_HaveChar = false;
					GameCanvas.serverScr.switchToMe();
				}
				else
				{
					ServerListScreen.SetIpSelect(Rms.loadRMSInt(ServerListScreen.RMS_svselect), false);
					if (ServerListScreen.listChar != null && ServerListScreen.listChar[ServerListScreen.ipSelect] != null)
					{
						GameCanvas._SelectCharScr.SetInfoChar(ServerListScreen.listChar[ServerListScreen.ipSelect]);
					}
					else
					{
						GameCanvas.serverScreen.Login_New();
					}
				}
			}
		}
		catch (Exception ex)
		{
			Res.outz(">>>>read.isEXTRA_LINK  errr:");
			GameCanvas.serverScr.switchToMe();
		}
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x00041FBC File Offset: 0x000401BC
	public ItemOption readItemOption(Message msg)
	{
		ItemOption itemOption = null;
		try
		{
			int num = (int)msg.reader().readShort();
			int num2 = msg.reader().readInt();
			if (num != -1)
			{
				itemOption = new ItemOption(num, num2);
			}
		}
		catch (Exception ex)
		{
			Res.err(">>>>read.ItemOption  errr:");
		}
		return itemOption;
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x00042018 File Offset: 0x00040218
	public void read_cmdExtraBig(Message msg)
	{
		try
		{
			sbyte b = msg.reader().readByte();
			mSystem.println(">>---read_cmdExtraBig-sub:" + b);
			if ((int)b == 0)
			{
				this.loadItemNew(msg.reader(), 1, true);
			}
		}
		catch (Exception ex)
		{
		}
	}

	// Token: 0x04000A20 RID: 2592
	protected static Controller me;

	// Token: 0x04000A21 RID: 2593
	protected static Controller me2;

	// Token: 0x04000A22 RID: 2594
	public Message messWait;

	// Token: 0x04000A23 RID: 2595
	public static bool isLoadingData = false;

	// Token: 0x04000A24 RID: 2596
	public static bool isConnectOK;

	// Token: 0x04000A25 RID: 2597
	public static bool isConnectionFail;

	// Token: 0x04000A26 RID: 2598
	public static bool isDisconnected;

	// Token: 0x04000A27 RID: 2599
	public static bool isMain;

	// Token: 0x04000A28 RID: 2600
	private float demCount;

	// Token: 0x04000A29 RID: 2601
	private int move;

	// Token: 0x04000A2A RID: 2602
	private int total;

	// Token: 0x04000A2B RID: 2603
	public static bool isStopReadMessage;

	// Token: 0x04000A2C RID: 2604
	public static bool isGet_CLIENT_INFO = false;

	// Token: 0x04000A2D RID: 2605
	public static MyHashTable frameHT_NEWBOSS = new MyHashTable();

	// Token: 0x04000A2E RID: 2606
	public const sbyte PHUBAN_TYPE_CHIENTRUONGNAMEK = 0;

	// Token: 0x04000A2F RID: 2607
	public const sbyte PHUBAN_START = 0;

	// Token: 0x04000A30 RID: 2608
	public const sbyte PHUBAN_UPDATE_POINT = 1;

	// Token: 0x04000A31 RID: 2609
	public const sbyte PHUBAN_END = 2;

	// Token: 0x04000A32 RID: 2610
	public const sbyte PHUBAN_LIFE = 4;

	// Token: 0x04000A33 RID: 2611
	public const sbyte PHUBAN_INFO = 5;

	// Token: 0x04000A34 RID: 2612
	public static bool isEXTRA_LINK = false;
}
