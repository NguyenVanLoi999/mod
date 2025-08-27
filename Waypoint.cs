using System;

// Token: 0x02000097 RID: 151
public class Waypoint : IActionListener
{
	// Token: 0x060004C6 RID: 1222 RVA: 0x0002F7F8 File Offset: 0x0002D9F8
	public Waypoint(short minX, short minY, short maxX, short maxY, bool isEnter, bool isOffline, string name)
	{
		this.minX = minX;
		this.minY = minY;
		this.maxX = maxX;
		this.maxY = maxY;
		name = Res.changeString(name);
		this.isEnter = isEnter;
		this.isOffline = isOffline;
		if ((TileMap.mapID == 21 || TileMap.mapID == 22 || TileMap.mapID == 23) && this.minX >= 0 && this.minX <= 24)
		{
			return;
		}
		if (((TileMap.mapID == 0 && global::Char.myCharz().cgender != 0) || (TileMap.mapID == 7 && global::Char.myCharz().cgender != 1) || (TileMap.mapID == 14 && global::Char.myCharz().cgender != 2)) && isOffline)
		{
			return;
		}
		if (!TileMap.isInAirMap() && TileMap.mapID != 47)
		{
			if (!isEnter && !isOffline)
			{
				this.popup = new PopUp(name, (int)minX, (int)(minY - 24));
				this.popup.command = new Command(null, this, 1, this);
				this.popup.isWayPoint = true;
				this.popup.isPaint = false;
				PopUp.addPopUp(this.popup);
			}
			else
			{
				if (TileMap.isTrainingMap())
				{
					this.popup = new PopUp(name, (int)minX, (int)(minY - 16));
				}
				else
				{
					int num = (int)(minX + (maxX - minX) / 2);
					this.popup = new PopUp(name, num, (int)(minY - ((minY == 0) ? -32 : 16)));
				}
				this.popup.command = new Command(null, this, 2, this);
				this.popup.isWayPoint = true;
				this.popup.isPaint = false;
				PopUp.addPopUp(this.popup);
			}
			TileMap.vGo.addElement(this);
			return;
		}
		if (minY > 150 && TileMap.isInAirMap())
		{
			return;
		}
		this.popup = new PopUp(name, (int)(minX + (maxX - minX) / 2), (int)(maxY - ((minX <= 100) ? 48 : 24)));
		this.popup.command = new Command(null, this, 1, this);
		this.popup.isWayPoint = true;
		this.popup.isPaint = false;
		PopUp.addPopUp(this.popup);
		TileMap.vGo.addElement(this);
	}

	// Token: 0x060004C7 RID: 1223 RVA: 0x0002FA54 File Offset: 0x0002DC54
	public void perform(int idAction, object p)
	{
		if (idAction != 1)
		{
			if (idAction == 2)
			{
				GameScr.gI().auto = 0;
				if (global::Char.myCharz().isInEnterOfflinePoint() != null)
				{
					Service.gI().charMove();
					InfoDlg.showWait();
					Service.gI().getMapOffline();
					global::Char.ischangingMap = true;
				}
				else if (global::Char.myCharz().isInEnterOnlinePoint() != null)
				{
					Service.gI().charMove();
					Service.gI().requestChangeMap();
					global::Char.isLockKey = true;
					global::Char.ischangingMap = true;
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
					InfoDlg.showWait();
				}
				else
				{
					int num = (int)((this.minX + this.maxX) / 2);
					int num2 = (int)this.maxY;
					global::Char.myCharz().currentMovePoint = new MovePoint(num, num2);
					global::Char.myCharz().cdir = ((global::Char.myCharz().cx - global::Char.myCharz().currentMovePoint.xEnd <= 0) ? 1 : (-1));
					global::Char.myCharz().endMovePointCommand = new Command(null, this, 2, null);
				}
			}
		}
		else
		{
			int num3 = (int)((this.minX + this.maxX) / 2);
			int num4 = (int)this.maxY;
			if (this.maxY > this.minY + 24)
			{
				num4 = (int)((this.minY + this.maxY) / 2);
			}
			GameScr.gI().auto = 0;
			global::Char.myCharz().currentMovePoint = new MovePoint(num3, num4);
			global::Char.myCharz().cdir = ((global::Char.myCharz().cx - global::Char.myCharz().currentMovePoint.xEnd <= 0) ? 1 : (-1));
			Service.gI().charMove();
		}
	}

	// Token: 0x04000851 RID: 2129
	public short minX;

	// Token: 0x04000852 RID: 2130
	public short minY;

	// Token: 0x04000853 RID: 2131
	public short maxX;

	// Token: 0x04000854 RID: 2132
	public short maxY;

	// Token: 0x04000855 RID: 2133
	public bool isEnter;

	// Token: 0x04000856 RID: 2134
	public bool isOffline;

	// Token: 0x04000857 RID: 2135
	public PopUp popup;
}
