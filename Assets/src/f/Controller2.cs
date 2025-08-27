using System;
using Assets.src.g;

namespace Assets.src.f
{
	// Token: 0x0200009A RID: 154
	internal class Controller2
	{
		// Token: 0x060004F2 RID: 1266 RVA: 0x00042078 File Offset: 0x00040278
		public static void readMessage(Message msg)
		{
			try
			{
				sbyte command = msg.command;
				switch ((int)command + 128)
				{
				case 0:
					Controller2.readInfoEffChar(msg);
					break;
				case 1:
					Controller2.readLuckyRound(msg);
					break;
				case 2:
				{
					sbyte b = msg.reader().readByte();
					Res.outz("type quay= " + b);
					if ((int)b == 1)
					{
						sbyte b2 = msg.reader().readByte();
						string text = msg.reader().readUTF();
						string text2 = msg.reader().readUTF();
						GameScr.gI().showWinNumber(text, text2);
					}
					if ((int)b == 0)
					{
						GameScr.gI().showYourNumber(msg.reader().readUTF());
					}
					break;
				}
				case 3:
				{
					ChatTextField.gI().isShow = false;
					string text3 = msg.reader().readUTF();
					Res.outz("titile= " + text3);
					sbyte b3 = msg.reader().readByte();
					ClientInput.gI().setInput((int)b3, text3);
					for (int i = 0; i < (int)b3; i++)
					{
						ClientInput.gI().tf[i].name = msg.reader().readUTF();
						sbyte b4 = msg.reader().readByte();
						if ((int)b4 == 0)
						{
							ClientInput.gI().tf[i].setIputType(TField.INPUT_TYPE_NUMERIC);
						}
						if ((int)b4 == 1)
						{
							ClientInput.gI().tf[i].setIputType(TField.INPUT_TYPE_ANY);
						}
						if ((int)b4 == 2)
						{
							ClientInput.gI().tf[i].setIputType(TField.INPUT_TYPE_PASSWORD);
						}
					}
					break;
				}
				case 4:
				{
					sbyte b5 = msg.reader().readByte();
					sbyte b6 = msg.reader().readByte();
					if ((int)b6 == 0)
					{
						if ((int)b5 == 2)
						{
							int num = msg.reader().readInt();
							if (num == global::Char.myCharz().charID)
							{
								global::Char.myCharz().removeEffect();
							}
							else if (GameScr.findCharInMap(num) != null)
							{
								GameScr.findCharInMap(num).removeEffect();
							}
						}
						int num2 = (int)msg.reader().readUnsignedByte();
						int num3 = msg.reader().readInt();
						if (num2 == 32)
						{
							if ((int)b5 == 1)
							{
								int num4 = msg.reader().readInt();
								if (num3 == global::Char.myCharz().charID)
								{
									global::Char.myCharz().holdEffID = num2;
									GameScr.findCharInMap(num4).setHoldChar(global::Char.myCharz());
								}
								else if (GameScr.findCharInMap(num3) != null && num4 != global::Char.myCharz().charID)
								{
									GameScr.findCharInMap(num3).holdEffID = num2;
									GameScr.findCharInMap(num4).setHoldChar(GameScr.findCharInMap(num3));
								}
								else if (GameScr.findCharInMap(num3) != null && num4 == global::Char.myCharz().charID)
								{
									GameScr.findCharInMap(num3).holdEffID = num2;
									global::Char.myCharz().setHoldChar(GameScr.findCharInMap(num3));
								}
							}
							else if (num3 == global::Char.myCharz().charID)
							{
								global::Char.myCharz().removeHoleEff();
							}
							else if (GameScr.findCharInMap(num3) != null)
							{
								GameScr.findCharInMap(num3).removeHoleEff();
							}
						}
						if (num2 == 33)
						{
							if ((int)b5 == 1)
							{
								if (num3 == global::Char.myCharz().charID)
								{
									global::Char.myCharz().protectEff = true;
								}
								else if (GameScr.findCharInMap(num3) != null)
								{
									GameScr.findCharInMap(num3).protectEff = true;
								}
							}
							else if (num3 == global::Char.myCharz().charID)
							{
								global::Char.myCharz().removeProtectEff();
							}
							else if (GameScr.findCharInMap(num3) != null)
							{
								GameScr.findCharInMap(num3).removeProtectEff();
							}
						}
						if (num2 == 39)
						{
							if ((int)b5 == 1)
							{
								if (num3 == global::Char.myCharz().charID)
								{
									global::Char.myCharz().huytSao = true;
								}
								else if (GameScr.findCharInMap(num3) != null)
								{
									GameScr.findCharInMap(num3).huytSao = true;
								}
							}
							else if (num3 == global::Char.myCharz().charID)
							{
								global::Char.myCharz().removeHuytSao();
							}
							else if (GameScr.findCharInMap(num3) != null)
							{
								GameScr.findCharInMap(num3).removeHuytSao();
							}
						}
						if (num2 == 40)
						{
							if ((int)b5 == 1)
							{
								if (num3 == global::Char.myCharz().charID)
								{
									global::Char.myCharz().blindEff = true;
								}
								else if (GameScr.findCharInMap(num3) != null)
								{
									GameScr.findCharInMap(num3).blindEff = true;
								}
							}
							else if (num3 == global::Char.myCharz().charID)
							{
								global::Char.myCharz().removeBlindEff();
							}
							else if (GameScr.findCharInMap(num3) != null)
							{
								GameScr.findCharInMap(num3).removeBlindEff();
							}
						}
						if (num2 == 41)
						{
							if ((int)b5 == 1)
							{
								if (num3 == global::Char.myCharz().charID)
								{
									global::Char.myCharz().sleepEff = true;
								}
								else if (GameScr.findCharInMap(num3) != null)
								{
									GameScr.findCharInMap(num3).sleepEff = true;
								}
							}
							else if (num3 == global::Char.myCharz().charID)
							{
								global::Char.myCharz().removeSleepEff();
							}
							else if (GameScr.findCharInMap(num3) != null)
							{
								GameScr.findCharInMap(num3).removeSleepEff();
							}
						}
						if (num2 == 42)
						{
							if ((int)b5 == 1)
							{
								if (num3 == global::Char.myCharz().charID)
								{
									global::Char.myCharz().stone = true;
								}
							}
							else if (num3 == global::Char.myCharz().charID)
							{
								global::Char.myCharz().stone = false;
							}
						}
					}
					if ((int)b6 == 1)
					{
						int num5 = (int)msg.reader().readUnsignedByte();
						sbyte b7 = msg.reader().readByte();
						Res.outz(string.Concat(new object[] { "modbHoldID= ", b7, " skillID= ", num5, "eff ID= ", b5 }));
						if (num5 == 32)
						{
							if ((int)b5 == 1)
							{
								int num6 = msg.reader().readInt();
								if (num6 == global::Char.myCharz().charID)
								{
									GameScr.findMobInMap(b7).holdEffID = num5;
									global::Char.myCharz().setHoldMob(GameScr.findMobInMap(b7));
								}
								else if (GameScr.findCharInMap(num6) != null)
								{
									GameScr.findMobInMap(b7).holdEffID = num5;
									GameScr.findCharInMap(num6).setHoldMob(GameScr.findMobInMap(b7));
								}
							}
							else
							{
								GameScr.findMobInMap(b7).removeHoldEff();
							}
						}
						if (num5 == 40)
						{
							if ((int)b5 == 1)
							{
								GameScr.findMobInMap(b7).blindEff = true;
							}
							else
							{
								GameScr.findMobInMap(b7).removeBlindEff();
							}
						}
						if (num5 == 41)
						{
							if ((int)b5 == 1)
							{
								GameScr.findMobInMap(b7).sleepEff = true;
							}
							else
							{
								GameScr.findMobInMap(b7).removeSleepEff();
							}
						}
					}
					break;
				}
				case 5:
				{
					int num7 = msg.reader().readInt();
					if (GameScr.findCharInMap(num7) != null)
					{
						GameScr.findCharInMap(num7).perCentMp = (int)msg.reader().readByte();
					}
					break;
				}
				case 6:
				{
					short num8 = msg.reader().readShort();
					Npc npc = GameScr.findNPCInMap(num8);
					sbyte b8 = msg.reader().readByte();
					npc.duahau = new int[(int)b8];
					Res.outz("N DUA HAU= " + b8);
					for (int j = 0; j < (int)b8; j++)
					{
						npc.duahau[j] = (int)msg.reader().readShort();
					}
					npc.setStatus(msg.reader().readByte(), msg.reader().readInt());
					break;
				}
				case 7:
				{
					long num9 = mSystem.currentTimeMillis();
					Service.logMap = num9 - Service.curCheckMap;
					Service.gI().sendCheckMap();
					break;
				}
				case 8:
				{
					long num10 = mSystem.currentTimeMillis();
					Service.logController = num10 - Service.curCheckController;
					Service.gI().sendCheckController();
					break;
				}
				case 9:
					global::Char.myCharz().rank = msg.reader().readInt();
					break;
				default:
					switch (command)
					{
					case 121:
						mSystem.publicID = msg.reader().readUTF();
						mSystem.strAdmob = msg.reader().readUTF();
						Res.outz("SHOW AD public ID= " + mSystem.publicID);
						mSystem.createAdmob();
						break;
					case 122:
					{
						short num11 = msg.reader().readShort();
						Res.outz("second login = " + num11);
						LoginScr.timeLogin = num11;
						LoginScr.currTimeLogin = (LoginScr.lastTimeLogin = mSystem.currentTimeMillis());
						GameCanvas.endDlg();
						break;
					}
					case 123:
					{
						Res.outz("SET POSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSss");
						int num12 = msg.reader().readInt();
						short num13 = msg.reader().readShort();
						short num14 = msg.reader().readShort();
						sbyte b9 = msg.reader().readByte();
						global::Char @char = null;
						if (num12 == global::Char.myCharz().charID)
						{
							@char = global::Char.myCharz();
						}
						else if (GameScr.findCharInMap(num12) != null)
						{
							@char = GameScr.findCharInMap(num12);
						}
						if (@char != null)
						{
							ServerEffect.addServerEffect(((int)b9 != 0) ? 173 : 60, @char, 1);
							@char.setPos(num13, num14, b9);
						}
						break;
					}
					case 124:
					{
						short num15 = msg.reader().readShort();
						string text4 = msg.reader().readUTF();
						Res.outz(string.Concat(new object[] { "noi chuyen = ", text4, "npc ID= ", num15 }));
						Npc npc2 = GameScr.findNPCInMap(num15);
						if (npc2 != null)
						{
							npc2.addInfo(text4);
						}
						break;
					}
					case 125:
					{
						sbyte b10 = msg.reader().readByte();
						int num16 = msg.reader().readInt();
						if (num16 == global::Char.myCharz().charID)
						{
							global::Char.myCharz().setFusion(b10);
						}
						else if (GameScr.findCharInMap(num16) != null)
						{
							GameScr.findCharInMap(num16).setFusion(b10);
						}
						break;
					}
					default:
						switch (command)
						{
						case 48:
						{
							sbyte b11 = msg.reader().readByte();
							ServerListScreen.SetIpSelect((int)b11, false);
							GameCanvas.instance.doResetToLoginScr(GameCanvas.serverScreen);
							Session_ME.gI().close();
							GameCanvas.endDlg();
							ServerListScreen.waitToLogin = true;
							break;
						}
						default:
							switch (command)
							{
							case 100:
							{
								sbyte b12 = msg.reader().readByte();
								sbyte b13 = msg.reader().readByte();
								Item item = null;
								if ((int)b12 == 0)
								{
									item = global::Char.myCharz().arrItemBody[(int)b13];
								}
								if ((int)b12 == 1)
								{
									item = global::Char.myCharz().arrItemBag[(int)b13];
								}
								short num17 = msg.reader().readShort();
								if (num17 != -1)
								{
									item.template = ItemTemplates.get(num17);
									item.quantity = msg.reader().readInt();
									item.info = msg.reader().readUTF();
									item.content = msg.reader().readUTF();
									sbyte b14 = msg.reader().readByte();
									if ((int)b14 != 0)
									{
										item.itemOption = new ItemOption[(int)b14];
										for (int k = 0; k < item.itemOption.Length; k++)
										{
											ItemOption itemOption = Controller.gI().readItemOption(msg);
											if (itemOption != null)
											{
												item.itemOption[k] = itemOption;
											}
										}
									}
									if (item.quantity <= 0)
									{
									}
								}
								break;
							}
							case 101:
							{
								Res.outz("big boss--------------------------------------------------");
								BigBoss bigBoss = Mob.getBigBoss();
								if (bigBoss != null)
								{
									sbyte b15 = msg.reader().readByte();
									if ((int)b15 == 0 || (int)b15 == 1 || (int)b15 == 2 || (int)b15 == 4 || (int)b15 == 3)
									{
										if ((int)b15 == 3)
										{
											bigBoss.xTo = (bigBoss.xFirst = (int)msg.reader().readShort());
											bigBoss.yTo = (bigBoss.yFirst = (int)msg.reader().readShort());
											bigBoss.setFly();
										}
										else
										{
											sbyte b16 = msg.reader().readByte();
											Res.outz("CHUONG nChar= " + b16);
											global::Char[] array = new global::Char[(int)b16];
											long[] array2 = new long[(int)b16];
											for (int l = 0; l < (int)b16; l++)
											{
												int num18 = msg.reader().readInt();
												Res.outz("char ID=" + num18);
												array[l] = null;
												if (num18 != global::Char.myCharz().charID)
												{
													array[l] = GameScr.findCharInMap(num18);
												}
												else
												{
													array[l] = global::Char.myCharz();
												}
												array2[l] = msg.reader().readLong();
											}
											bigBoss.setAttack(array, array2, b15);
										}
									}
									if ((int)b15 == 5)
									{
										bigBoss.haftBody = true;
										bigBoss.status = 2;
									}
									if ((int)b15 == 6)
									{
										bigBoss.getDataB2();
										bigBoss.x = (int)msg.reader().readShort();
										bigBoss.y = (int)msg.reader().readShort();
									}
									if ((int)b15 == 7)
									{
										bigBoss.setAttack(null, null, b15);
									}
									if ((int)b15 == 8)
									{
										bigBoss.xTo = (bigBoss.xFirst = (int)msg.reader().readShort());
										bigBoss.yTo = (bigBoss.yFirst = (int)msg.reader().readShort());
										bigBoss.status = 2;
									}
									if ((int)b15 == 9)
									{
										bigBoss.x = (bigBoss.y = (bigBoss.xTo = (bigBoss.yTo = (bigBoss.xFirst = (bigBoss.yFirst = -1000)))));
									}
								}
								break;
							}
							case 102:
							{
								sbyte b17 = msg.reader().readByte();
								if ((int)b17 == 0 || (int)b17 == 1 || (int)b17 == 2 || (int)b17 == 6)
								{
									BigBoss2 bigBoss2 = Mob.getBigBoss2();
									if (bigBoss2 == null)
									{
										break;
									}
									if ((int)b17 == 6)
									{
										bigBoss2.x = (bigBoss2.y = (bigBoss2.xTo = (bigBoss2.yTo = (bigBoss2.xFirst = (bigBoss2.yFirst = -1000)))));
										break;
									}
									sbyte b18 = msg.reader().readByte();
									global::Char[] array3 = new global::Char[(int)b18];
									long[] array4 = new long[(int)b18];
									for (int m = 0; m < (int)b18; m++)
									{
										int num19 = msg.reader().readInt();
										array3[m] = null;
										if (num19 != global::Char.myCharz().charID)
										{
											array3[m] = GameScr.findCharInMap(num19);
										}
										else
										{
											array3[m] = global::Char.myCharz();
										}
										array4[m] = msg.reader().readLong();
									}
									bigBoss2.setAttack(array3, array4, b17);
								}
								if ((int)b17 == 3 || (int)b17 == 4 || (int)b17 == 5 || (int)b17 == 7)
								{
									BachTuoc bachTuoc = Mob.getBachTuoc();
									if (bachTuoc == null)
									{
										break;
									}
									if ((int)b17 == 7)
									{
										bachTuoc.x = (bachTuoc.y = (bachTuoc.xTo = (bachTuoc.yTo = (bachTuoc.xFirst = (bachTuoc.yFirst = -1000)))));
										break;
									}
									if ((int)b17 == 3 || (int)b17 == 4)
									{
										sbyte b19 = msg.reader().readByte();
										global::Char[] array5 = new global::Char[(int)b19];
										long[] array6 = new long[(int)b19];
										for (int n = 0; n < (int)b19; n++)
										{
											int num20 = msg.reader().readInt();
											array5[n] = null;
											if (num20 != global::Char.myCharz().charID)
											{
												array5[n] = GameScr.findCharInMap(num20);
											}
											else
											{
												array5[n] = global::Char.myCharz();
											}
											array6[n] = msg.reader().readLong();
										}
										bachTuoc.setAttack(array5, array6, b17);
									}
									if ((int)b17 == 5)
									{
										short num21 = msg.reader().readShort();
										bachTuoc.move(num21);
									}
								}
								if ((int)b17 > 9 && (int)b17 < 30)
								{
									Controller2.readActionBoss(msg, (int)b17);
								}
								break;
							}
							default:
								if (command != 113)
								{
									if (command != 114)
									{
										if (command != 31)
										{
											if (command != 42)
											{
												if (command == 93)
												{
													string text5 = msg.reader().readUTF();
													text5 = Res.changeString(text5);
													GameScr.gI().chatVip(text5);
												}
											}
											else
											{
												GameCanvas.endDlg();
												LoginScr.isContinueToLogin = false;
												global::Char.isLoadingMap = false;
												sbyte b20 = msg.reader().readByte();
												if (GameCanvas.registerScr == null)
												{
													GameCanvas.registerScr = new RegisterScreen(b20);
												}
												GameCanvas.registerScr.switchToMe();
											}
										}
										else
										{
											int num22 = msg.reader().readInt();
											sbyte b21 = msg.reader().readByte();
											if ((int)b21 == 1)
											{
												short num23 = msg.reader().readShort();
												sbyte b22 = -1;
												int[] array7 = null;
												short num24 = 0;
												short num25 = 0;
												try
												{
													b22 = msg.reader().readByte();
													if ((int)b22 > 0)
													{
														sbyte b23 = msg.reader().readByte();
														array7 = new int[(int)b23];
														for (int num26 = 0; num26 < (int)b23; num26++)
														{
															array7[num26] = (int)msg.reader().readByte();
														}
														num24 = msg.reader().readShort();
														num25 = msg.reader().readShort();
													}
												}
												catch (Exception ex)
												{
												}
												if (num22 == global::Char.myCharz().charID)
												{
													global::Char.myCharz().petFollow = new PetFollow();
													global::Char.myCharz().petFollow.smallID = num23;
													if ((int)b22 > 0)
													{
														global::Char.myCharz().petFollow.SetImg((int)b22, array7, (int)num24, (int)num25);
													}
												}
												else
												{
													global::Char char2 = GameScr.findCharInMap(num22);
													char2.petFollow = new PetFollow();
													char2.petFollow.smallID = num23;
													if ((int)b22 > 0)
													{
														char2.petFollow.SetImg((int)b22, array7, (int)num24, (int)num25);
													}
												}
											}
											else if (num22 == global::Char.myCharz().charID)
											{
												global::Char.myCharz().petFollow.remove();
												global::Char.myCharz().petFollow = null;
											}
											else
											{
												global::Char char3 = GameScr.findCharInMap(num22);
												char3.petFollow.remove();
												char3.petFollow = null;
											}
										}
									}
									else
									{
										try
										{
											string text6 = msg.reader().readUTF();
											mSystem.curINAPP = msg.reader().readByte();
											mSystem.maxINAPP = msg.reader().readByte();
										}
										catch (Exception ex2)
										{
										}
									}
								}
								else
								{
									int num27 = 0;
									int num28 = 0;
									int num29 = 0;
									short num30 = 0;
									short num31 = 0;
									short num32 = -1;
									try
									{
										num27 = (int)msg.reader().readByte();
										num28 = (int)msg.reader().readByte();
										num29 = (int)msg.reader().readShort();
										num30 = msg.reader().readShort();
										num31 = msg.reader().readShort();
										num32 = msg.reader().readShort();
									}
									catch (Exception ex3)
									{
									}
									EffecMn.addEff(new Effect(num29, (int)num30, (int)num31, num28, num27, (int)num32));
								}
								break;
							}
							break;
						case 51:
						{
							int num33 = msg.reader().readInt();
							Mabu mabu = (Mabu)GameScr.findCharInMap(num33);
							sbyte b24 = msg.reader().readByte();
							short num34 = msg.reader().readShort();
							short num35 = msg.reader().readShort();
							sbyte b25 = msg.reader().readByte();
							global::Char[] array8 = new global::Char[(int)b25];
							long[] array9 = new long[(int)b25];
							for (int num36 = 0; num36 < (int)b25; num36++)
							{
								int num37 = msg.reader().readInt();
								Res.outz("char ID=" + num37);
								array8[num36] = null;
								if (num37 != global::Char.myCharz().charID)
								{
									array8[num36] = GameScr.findCharInMap(num37);
								}
								else
								{
									array8[num36] = global::Char.myCharz();
								}
								array9[num36] = msg.reader().readLong();
							}
							mabu.setSkill(b24, num34, num35, array8, array9);
							break;
						}
						case 52:
						{
							sbyte b26 = msg.reader().readByte();
							if ((int)b26 == 1)
							{
								int num38 = msg.reader().readInt();
								if (num38 == global::Char.myCharz().charID)
								{
									global::Char.myCharz().setMabuHold(true);
									global::Char.myCharz().cx = (int)msg.reader().readShort();
									global::Char.myCharz().cy = (int)msg.reader().readShort();
								}
								else
								{
									global::Char char4 = GameScr.findCharInMap(num38);
									if (char4 != null)
									{
										char4.setMabuHold(true);
										char4.cx = (int)msg.reader().readShort();
										char4.cy = (int)msg.reader().readShort();
									}
								}
							}
							if ((int)b26 == 0)
							{
								int num39 = msg.reader().readInt();
								if (num39 == global::Char.myCharz().charID)
								{
									global::Char.myCharz().setMabuHold(false);
								}
								else
								{
									global::Char char5 = GameScr.findCharInMap(num39);
									if (char5 != null)
									{
										char5.setMabuHold(false);
									}
								}
							}
							if ((int)b26 == 2)
							{
								int num40 = msg.reader().readInt();
								int num41 = msg.reader().readInt();
								Mabu mabu2 = (Mabu)GameScr.findCharInMap(num40);
								mabu2.eat(num41);
							}
							if ((int)b26 == 3)
							{
								GameScr.mabuPercent = msg.reader().readByte();
							}
							break;
						}
						}
						break;
					case 127:
						Controller2.readInfoRada(msg);
						break;
					}
					break;
				case 11:
					GameScr.gI().tMabuEff = 0;
					GameScr.gI().percentMabu = msg.reader().readByte();
					if ((int)GameScr.gI().percentMabu == 100)
					{
						GameScr.gI().mabuEff = true;
					}
					if ((int)GameScr.gI().percentMabu == 101)
					{
						Npc.mabuEff = true;
					}
					break;
				case 12:
					GameScr.canAutoPlay = (int)msg.reader().readByte() == 1;
					break;
				case 13:
					global::Char.myCharz().setPowerInfo(msg.reader().readUTF(), msg.reader().readShort(), msg.reader().readShort(), msg.reader().readShort());
					break;
				case 15:
				{
					sbyte[] array10 = new sbyte[10];
					for (int num42 = 0; num42 < 10; num42++)
					{
						array10[num42] = msg.reader().readByte();
						Res.outz("vlue i= " + array10[num42]);
					}
					GameScr.gI().onKSkill(array10);
					GameScr.gI().onOSkill(array10);
					GameScr.gI().onCSkill(array10);
					break;
				}
				case 17:
				{
					short num43 = msg.reader().readShort();
					ImageSource.vSource = new MyVector();
					for (int num44 = 0; num44 < (int)num43; num44++)
					{
						string text7 = msg.reader().readUTF();
						sbyte b27 = msg.reader().readByte();
						ImageSource.vSource.addElement(new ImageSource(text7, b27));
					}
					ImageSource.checkRMS();
					ImageSource.saveRMS();
					break;
				}
				case 18:
				{
					sbyte b28 = msg.reader().readByte();
					if ((int)b28 == 1)
					{
						int num45 = msg.reader().readInt();
						sbyte[] array11 = Rms.loadRMS(num45 + string.Empty);
						if (array11 == null)
						{
							Service.gI().sendServerData(1, -1, null);
						}
						else
						{
							Service.gI().sendServerData(1, num45, array11);
						}
					}
					if ((int)b28 == 0)
					{
						int num46 = msg.reader().readInt();
						short num47 = msg.reader().readShort();
						sbyte[] array12 = new sbyte[(int)num47];
						msg.reader().read(ref array12, 0, (int)num47);
						Rms.saveRMS(num46 + string.Empty, array12);
					}
					break;
				}
				case 22:
				{
					short num48 = msg.reader().readShort();
					int num49 = (int)msg.reader().readShort();
					if (ItemTime.isExistItem((int)num48))
					{
						ItemTime.getItemById((int)num48).initTime(num49);
					}
					else
					{
						ItemTime itemTime = new ItemTime(num48, num49);
						global::Char.vItemTime.addElement(itemTime);
					}
					break;
				}
				case 23:
					TransportScr.gI().time = 0;
					TransportScr.gI().maxTime = msg.reader().readShort();
					TransportScr.gI().last = (TransportScr.gI().curr = mSystem.currentTimeMillis());
					TransportScr.gI().type = msg.reader().readByte();
					TransportScr.gI().switchToMe();
					break;
				case 25:
				{
					sbyte b29 = msg.reader().readByte();
					if ((int)b29 == 0)
					{
						GameCanvas.panel.vFlag.removeAllElements();
						sbyte b30 = msg.reader().readByte();
						for (int num50 = 0; num50 < (int)b30; num50++)
						{
							Item item2 = new Item();
							short num51 = msg.reader().readShort();
							if (num51 != -1)
							{
								item2.template = ItemTemplates.get(num51);
								sbyte b31 = msg.reader().readByte();
								if ((int)b31 != -1)
								{
									item2.itemOption = new ItemOption[(int)b31];
									for (int num52 = 0; num52 < item2.itemOption.Length; num52++)
									{
										ItemOption itemOption2 = Controller.gI().readItemOption(msg);
										if (itemOption2 != null)
										{
											item2.itemOption[num52] = itemOption2;
										}
									}
								}
							}
							GameCanvas.panel.vFlag.addElement(item2);
						}
						GameCanvas.panel.setTypeFlag();
						GameCanvas.panel.show();
					}
					else if ((int)b29 == 1)
					{
						int num53 = msg.reader().readInt();
						sbyte b32 = msg.reader().readByte();
						Res.outz(string.Concat(new object[] { "---------------actionFlag1:  ", num53, " : ", b32 }));
						if (num53 == global::Char.myCharz().charID)
						{
							global::Char.myCharz().cFlag = b32;
						}
						else if (GameScr.findCharInMap(num53) != null)
						{
							GameScr.findCharInMap(num53).cFlag = b32;
						}
						GameScr.gI().getFlagImage(num53, b32);
					}
					else if ((int)b29 == 2)
					{
						sbyte b33 = msg.reader().readByte();
						int num54 = (int)msg.reader().readShort();
						PKFlag pkflag = new PKFlag();
						pkflag.cflag = b33;
						pkflag.IDimageFlag = num54;
						GameScr.vFlag.addElement(pkflag);
						for (int num55 = 0; num55 < GameScr.vFlag.size(); num55++)
						{
							PKFlag pkflag2 = (PKFlag)GameScr.vFlag.elementAt(num55);
							Res.outz(string.Concat(new object[] { "i: ", num55, "  cflag: ", pkflag2.cflag, "   IDimageFlag: ", pkflag2.IDimageFlag }));
						}
						for (int num56 = 0; num56 < GameScr.vCharInMap.size(); num56++)
						{
							global::Char char6 = (global::Char)GameScr.vCharInMap.elementAt(num56);
							if (char6 != null && (int)char6.cFlag == (int)b33)
							{
								char6.flagImage = num54;
							}
						}
						if ((int)global::Char.myCharz().cFlag == (int)b33)
						{
							global::Char.myCharz().flagImage = num54;
						}
					}
					break;
				}
				case 26:
				{
					sbyte b34 = msg.reader().readByte();
					if ((int)b34 != 0)
					{
						if ((int)b34 == 1)
						{
							GameCanvas.loginScr.isLogin2 = false;
							Service.gI().login(Rms.loadRMSString("acc"), Rms.loadRMSString("pass"), GameMidlet.VERSION, 0);
							LoginScr.isLoggingIn = true;
						}
					}
					break;
				}
				case 27:
				{
					GameCanvas.loginScr.isLogin2 = true;
					GameCanvas.connect();
					string text8 = msg.reader().readUTF();
					Rms.saveRMSString("userAo" + ServerListScreen.ipSelect, text8);
					Service.gI().setClientType();
					Service.gI().login(text8, string.Empty, GameMidlet.VERSION, 1);
					break;
				}
				case 28:
				{
					InfoDlg.hide();
					bool flag = false;
					if (GameCanvas.w > 2 * Panel.WIDTH_PANEL)
					{
						flag = true;
					}
					sbyte b35 = msg.reader().readByte();
					if ((int)b35 >= 0)
					{
						Res.outz("t Indxe= " + b35);
						GameCanvas.panel.maxPageShop[(int)b35] = (int)msg.reader().readByte();
						GameCanvas.panel.currPageShop[(int)b35] = (int)msg.reader().readByte();
						Res.outz(string.Concat(new object[]
						{
							"max page= ",
							GameCanvas.panel.maxPageShop[(int)b35],
							" curr page= ",
							GameCanvas.panel.currPageShop[(int)b35]
						}));
						int num57 = (int)msg.reader().readUnsignedByte();
						global::Char.myCharz().arrItemShop[(int)b35] = new Item[num57];
						for (int num58 = 0; num58 < num57; num58++)
						{
							short num59 = msg.reader().readShort();
							if (num59 != -1)
							{
								Res.outz("template id= " + num59);
								global::Char.myCharz().arrItemShop[(int)b35][num58] = new Item();
								global::Char.myCharz().arrItemShop[(int)b35][num58].template = ItemTemplates.get(num59);
								global::Char.myCharz().arrItemShop[(int)b35][num58].itemId = (int)msg.reader().readShort();
								global::Char.myCharz().arrItemShop[(int)b35][num58].buyCoin = msg.reader().readInt();
								global::Char.myCharz().arrItemShop[(int)b35][num58].buyGold = msg.reader().readInt();
								global::Char.myCharz().arrItemShop[(int)b35][num58].buyType = msg.reader().readByte();
								global::Char.myCharz().arrItemShop[(int)b35][num58].quantity = msg.reader().readInt();
								global::Char.myCharz().arrItemShop[(int)b35][num58].isMe = msg.reader().readByte();
								Panel.strWantToBuy = mResources.say_wat_do_u_want_to_buy;
								sbyte b36 = msg.reader().readByte();
								if ((int)b36 != -1)
								{
									global::Char.myCharz().arrItemShop[(int)b35][num58].itemOption = new ItemOption[(int)b36];
									for (int num60 = 0; num60 < global::Char.myCharz().arrItemShop[(int)b35][num58].itemOption.Length; num60++)
									{
										ItemOption itemOption3 = Controller.gI().readItemOption(msg);
										if (itemOption3 != null)
										{
											global::Char.myCharz().arrItemShop[(int)b35][num58].itemOption[num60] = itemOption3;
											global::Char.myCharz().arrItemShop[(int)b35][num58].compare = GameCanvas.panel.getCompare(global::Char.myCharz().arrItemShop[(int)b35][num58]);
										}
									}
								}
								sbyte b37 = msg.reader().readByte();
								if ((int)b37 == 1)
								{
									int num61 = (int)msg.reader().readShort();
									int num62 = (int)msg.reader().readShort();
									int num63 = (int)msg.reader().readShort();
									int num64 = (int)msg.reader().readShort();
									global::Char.myCharz().arrItemShop[(int)b35][num58].setPartTemp(num61, num62, num63, num64);
								}
								if (GameMidlet.intVERSION >= 237)
								{
									global::Char.myCharz().arrItemShop[(int)b35][num58].nameNguoiKyGui = msg.reader().readUTF();
									Res.err("nguoi ki gui  " + global::Char.myCharz().arrItemShop[(int)b35][num58].nameNguoiKyGui);
								}
							}
						}
						if (flag)
						{
							GameCanvas.panel2.setTabKiGui();
						}
						GameCanvas.panel.setTabShop();
						GameCanvas.panel.cmy = (GameCanvas.panel.cmtoY = 0);
					}
					break;
				}
				case 39:
					GameCanvas.open3Hour = (int)msg.reader().readByte() == 1;
					break;
				}
			}
			catch (Exception ex4)
			{
				Res.outz("=====> Controller2 " + ex4.StackTrace);
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00044294 File Offset: 0x00042494
		private static void readLuckyRound(Message msg)
		{
			try
			{
				sbyte b = msg.reader().readByte();
				if ((int)b == 0)
				{
					sbyte b2 = msg.reader().readByte();
					short[] array = new short[(int)b2];
					for (int i = 0; i < (int)b2; i++)
					{
						array[i] = msg.reader().readShort();
					}
					sbyte b3 = msg.reader().readByte();
					int num = msg.reader().readInt();
					short num2 = msg.reader().readShort();
					CrackBallScr.gI().SetCrackBallScr(array, (byte)b3, num, num2);
				}
				else if ((int)b == 1)
				{
					sbyte b4 = msg.reader().readByte();
					short[] array2 = new short[(int)b4];
					for (int j = 0; j < (int)b4; j++)
					{
						array2[j] = msg.reader().readShort();
					}
					CrackBallScr.gI().DoneCrackBallScr(array2);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00044398 File Offset: 0x00042598
		private static void readInfoRada(Message msg)
		{
			try
			{
				sbyte b = msg.reader().readByte();
				if ((int)b == 0)
				{
					RadarScr.gI();
					MyVector myVector = new MyVector(string.Empty);
					short num = msg.reader().readShort();
					int num2 = 0;
					for (int i = 0; i < (int)num; i++)
					{
						Info_RadaScr info_RadaScr = new Info_RadaScr();
						int num3 = (int)msg.reader().readShort();
						int num4 = i + 1;
						int num5 = (int)msg.reader().readShort();
						sbyte b2 = msg.reader().readByte();
						sbyte b3 = msg.reader().readByte();
						sbyte b4 = msg.reader().readByte();
						short num6 = -1;
						global::Char @char = null;
						sbyte b5 = msg.reader().readByte();
						if ((int)b5 == 0)
						{
							num6 = msg.reader().readShort();
						}
						else
						{
							int num7 = (int)msg.reader().readShort();
							int num8 = (int)msg.reader().readShort();
							int num9 = (int)msg.reader().readShort();
							int num10 = (int)msg.reader().readShort();
							@char = Info_RadaScr.SetCharInfo(num7, num8, num9, num10);
						}
						string text = msg.reader().readUTF();
						string text2 = msg.reader().readUTF();
						sbyte b6 = msg.reader().readByte();
						sbyte b7 = msg.reader().readByte();
						sbyte b8 = msg.reader().readByte();
						ItemOption[] array = null;
						if ((int)b8 != 0)
						{
							array = new ItemOption[(int)b8];
							for (int j = 0; j < array.Length; j++)
							{
								ItemOption itemOption = Controller.gI().readItemOption(msg);
								sbyte b9 = msg.reader().readByte();
								if (itemOption != null)
								{
									array[j] = itemOption;
									array[j].activeCard = b9;
								}
							}
						}
						info_RadaScr.SetInfo(num3, num4, num5, b2, b5, num6, text, text2, @char, array);
						info_RadaScr.SetLevel(b6);
						info_RadaScr.SetUse(b7);
						info_RadaScr.SetAmount(b3, b4);
						myVector.addElement(info_RadaScr);
						if ((int)b6 > 0)
						{
							num2++;
						}
					}
					RadarScr.gI().SetRadarScr(myVector, num2, (int)num);
					RadarScr.gI().switchToMe();
				}
				else if ((int)b == 1)
				{
					int num11 = (int)msg.reader().readShort();
					sbyte b10 = msg.reader().readByte();
					if (Info_RadaScr.GetInfo(RadarScr.list, num11) != null)
					{
						Info_RadaScr.GetInfo(RadarScr.list, num11).SetUse(b10);
					}
					RadarScr.SetListUse();
				}
				else if ((int)b == 2)
				{
					int num12 = (int)msg.reader().readShort();
					sbyte b11 = msg.reader().readByte();
					int num13 = 0;
					for (int k = 0; k < RadarScr.list.size(); k++)
					{
						Info_RadaScr info_RadaScr2 = (Info_RadaScr)RadarScr.list.elementAt(k);
						if (info_RadaScr2 != null)
						{
							if (info_RadaScr2.id == num12)
							{
								info_RadaScr2.SetLevel(b11);
							}
							if ((int)info_RadaScr2.level > 0)
							{
								num13++;
							}
						}
					}
					RadarScr.SetNum(num13, RadarScr.list.size());
					if (Info_RadaScr.GetInfo(RadarScr.listUse, num12) != null)
					{
						Info_RadaScr.GetInfo(RadarScr.listUse, num12).SetLevel(b11);
					}
				}
				else if ((int)b == 3)
				{
					int num14 = (int)msg.reader().readShort();
					sbyte b12 = msg.reader().readByte();
					sbyte b13 = msg.reader().readByte();
					if (Info_RadaScr.GetInfo(RadarScr.list, num14) != null)
					{
						Info_RadaScr.GetInfo(RadarScr.list, num14).SetAmount(b12, b13);
					}
					if (Info_RadaScr.GetInfo(RadarScr.listUse, num14) != null)
					{
						Info_RadaScr.GetInfo(RadarScr.listUse, num14).SetAmount(b12, b13);
					}
				}
				else if ((int)b == 4)
				{
					int num15 = msg.reader().readInt();
					short num16 = msg.reader().readShort();
					global::Char char2;
					if (num15 == global::Char.myCharz().charID)
					{
						char2 = global::Char.myCharz();
					}
					else
					{
						char2 = GameScr.findCharInMap(num15);
					}
					if (char2 != null)
					{
						char2.idAuraEff = num16;
						char2.idEff_Set_Item = (short)msg.reader().readByte();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000447E0 File Offset: 0x000429E0
		private static void readInfoEffChar(Message msg)
		{
			try
			{
				sbyte b = msg.reader().readByte();
				int num = msg.reader().readInt();
				global::Char @char;
				if (num == global::Char.myCharz().charID)
				{
					@char = global::Char.myCharz();
				}
				else
				{
					@char = GameScr.findCharInMap(num);
				}
				if ((int)b == 0)
				{
					int num2 = (int)msg.reader().readShort();
					int num3 = (int)msg.reader().readByte();
					int num4 = (int)msg.reader().readByte();
					short num5 = msg.reader().readShort();
					sbyte b2 = msg.reader().readByte();
					if (@char != null)
					{
						@char.addEffChar(new Effect(num2, @char, num3, num4, (int)num5, b2));
					}
				}
				else if ((int)b == 1)
				{
					int num6 = (int)msg.reader().readShort();
					if (@char != null)
					{
						@char.removeEffChar(0, num6);
					}
				}
				else if ((int)b == 2)
				{
					if (@char != null)
					{
						@char.removeEffChar(-1, 0);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x000448FC File Offset: 0x00042AFC
		private static void readActionBoss(Message msg, int actionBoss)
		{
			try
			{
				sbyte b = msg.reader().readByte();
				NewBoss newBoss = Mob.getNewBoss(b);
				if (newBoss != null)
				{
					if (actionBoss == 10)
					{
						short num = msg.reader().readShort();
						short num2 = msg.reader().readShort();
						newBoss.move(num, num2);
					}
					if (actionBoss >= 11 && actionBoss <= 20)
					{
						sbyte b2 = msg.reader().readByte();
						global::Char[] array = new global::Char[(int)b2];
						long[] array2 = new long[(int)b2];
						for (int i = 0; i < (int)b2; i++)
						{
							int num3 = msg.reader().readInt();
							array[i] = null;
							if (num3 != global::Char.myCharz().charID)
							{
								array[i] = GameScr.findCharInMap(num3);
							}
							else
							{
								array[i] = global::Char.myCharz();
							}
							array2[i] = msg.reader().readLong();
						}
						sbyte b3 = msg.reader().readByte();
						newBoss.setAttack(array, array2, (sbyte)(actionBoss - 10), b3);
					}
					if (actionBoss == 21)
					{
						newBoss.xTo = (int)msg.reader().readShort();
						newBoss.yTo = (int)msg.reader().readShort();
						newBoss.setFly();
					}
					if (actionBoss == 22)
					{
					}
					if (actionBoss == 23)
					{
						newBoss.setDie();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}
	}
}
