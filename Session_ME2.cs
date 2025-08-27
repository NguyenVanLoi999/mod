using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

// Token: 0x02000028 RID: 40
public class Session_ME2 : ISession
{
	// Token: 0x06000173 RID: 371 RVA: 0x000049AD File Offset: 0x00002BAD
	public Session_ME2()
	{
		Debug.Log("init Session_ME");
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00004AE8 File Offset: 0x00002CE8
	public void clearSendingMessage()
	{
		Session_ME2.sender.sendingMessage.Clear();
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00004AF9 File Offset: 0x00002CF9
	public static Session_ME2 gI()
	{
		if (Session_ME2.instance == null)
		{
			Session_ME2.instance = new Session_ME2();
		}
		return Session_ME2.instance;
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00004B14 File Offset: 0x00002D14
	public bool isConnected()
	{
		return Session_ME2.connected && Session_ME2.sc != null && Session_ME2.dis != null;
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00004B38 File Offset: 0x00002D38
	public void setHandler(IMessageHandler msgHandler)
	{
		Session_ME2.messageHandler = msgHandler;
	}

	// Token: 0x06000178 RID: 376 RVA: 0x0000EC34 File Offset: 0x0000CE34
	public void connect(string host, int port)
	{
		if (Session_ME2.connected || Session_ME2.connecting)
		{
			return;
		}
		if (mSystem.currentTimeMillis() < this.timeWaitConnect)
		{
			return;
		}
		this.timeWaitConnect = mSystem.currentTimeMillis() + 50L;
		this.host = host;
		this.port = port;
		Session_ME2.getKeyComplete = false;
		this.close();
		Debug.Log("connecting...!");
		Debug.Log("host: " + host);
		Debug.Log("port: " + port);
		Session_ME2.initThread = new Thread(new ThreadStart(this.NetworkInit));
		Session_ME2.initThread.Start();
	}

	// Token: 0x06000179 RID: 377 RVA: 0x0000ECE0 File Offset: 0x0000CEE0
	private void NetworkInit()
	{
		Session_ME2.isCancel = false;
		Session_ME2.connecting = true;
		Thread.CurrentThread.Priority = global::System.Threading.ThreadPriority.Highest;
		Session_ME2.connected = true;
		try
		{
			this.doConnect(this.host, this.port);
			Session_ME2.messageHandler.onConnectOK(Session_ME2.isMainSession);
		}
		catch (Exception ex)
		{
			if (Session_ME2.messageHandler != null)
			{
				this.close();
				Session_ME2.messageHandler.onConnectionFail(Session_ME2.isMainSession);
			}
		}
	}

	// Token: 0x0600017A RID: 378 RVA: 0x0000ED68 File Offset: 0x0000CF68
	public void doConnect(string host, int port)
	{
		Session_ME2.sc = new TcpClient();
		Session_ME2.sc.Connect(host, port);
		Session_ME2.dataStream = Session_ME2.sc.GetStream();
		Session_ME2.dis = new BinaryReader(Session_ME2.dataStream, new UTF8Encoding());
		Session_ME2.dos = new BinaryWriter(Session_ME2.dataStream, new UTF8Encoding());
		Session_ME2.sendThread = new Thread(new ThreadStart(Session_ME2.sender.run));
		Session_ME2.sendThread.Start();
		Session_ME2.MessageCollector messageCollector = new Session_ME2.MessageCollector();
		Cout.LogError("new -----");
		Session_ME2.collectorThread = new Thread(new ThreadStart(messageCollector.run));
		Session_ME2.collectorThread.Start();
		Session_ME2.timeConnected = Session_ME2.currentTimeMillis();
		Session_ME2.connecting = false;
		Session_ME2.doSendMessage(new Message(-27));
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00004B40 File Offset: 0x00002D40
	public void sendMessage(Message message)
	{
		Res.outz("SEND MSG: " + message.command);
		Session_ME2.sender.AddMessage(message);
	}

	// Token: 0x0600017C RID: 380 RVA: 0x0000EE34 File Offset: 0x0000D034
	private static void doSendMessage(Message m)
	{
		sbyte[] data = m.getData();
		try
		{
			if (Session_ME2.getKeyComplete)
			{
				sbyte b = Session_ME2.writeKey(m.command);
				Session_ME2.dos.Write(b);
			}
			else
			{
				Session_ME2.dos.Write(m.command);
			}
			if (data != null)
			{
				int num = data.Length;
				if (Session_ME2.getKeyComplete)
				{
					int num2 = (int)Session_ME2.writeKey((sbyte)(num >> 8));
					Session_ME2.dos.Write((sbyte)num2);
					int num3 = (int)Session_ME2.writeKey((sbyte)(num & 255));
					Session_ME2.dos.Write((sbyte)num3);
				}
				else
				{
					Session_ME2.dos.Write((ushort)num);
				}
				if (Session_ME2.getKeyComplete)
				{
					for (int i = 0; i < data.Length; i++)
					{
						sbyte b2 = Session_ME2.writeKey(data[i]);
						Session_ME2.dos.Write(b2);
					}
				}
				Session_ME2.sendByteCount += 5 + data.Length;
			}
			else
			{
				if (Session_ME2.getKeyComplete)
				{
					int num4 = 0;
					int num5 = (int)Session_ME2.writeKey((sbyte)(num4 >> 8));
					Session_ME2.dos.Write((sbyte)num5);
					int num6 = (int)Session_ME2.writeKey((sbyte)(num4 & 255));
					Session_ME2.dos.Write((sbyte)num6);
				}
				else
				{
					Session_ME2.dos.Write(0);
				}
				Session_ME2.sendByteCount += 5;
			}
			Session_ME2.dos.Flush();
		}
		catch (Exception ex)
		{
			Debug.Log(ex.StackTrace);
		}
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0000EFC4 File Offset: 0x0000D1C4
	public static sbyte readKey(sbyte b)
	{
		sbyte[] array = Session_ME2.key;
		sbyte b2 = Session_ME2.curR;
		Session_ME2.curR = (sbyte)((int)b2 + 1);
		sbyte b3 = (sbyte)((array[(int)b2] & 255) ^ ((int)b & 255));
		if ((int)Session_ME2.curR >= Session_ME2.key.Length)
		{
			Session_ME2.curR = (sbyte)((int)Session_ME2.curR % (int)((sbyte)Session_ME2.key.Length));
		}
		return b3;
	}

	// Token: 0x0600017E RID: 382 RVA: 0x0000F024 File Offset: 0x0000D224
	public static sbyte writeKey(sbyte b)
	{
		sbyte[] array = Session_ME2.key;
		sbyte b2 = Session_ME2.curW;
		Session_ME2.curW = (sbyte)((int)b2 + 1);
		sbyte b3 = (sbyte)((array[(int)b2] & 255) ^ ((int)b & 255));
		if ((int)Session_ME2.curW >= Session_ME2.key.Length)
		{
			Session_ME2.curW = (sbyte)((int)Session_ME2.curW % (int)((sbyte)Session_ME2.key.Length));
		}
		return b3;
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00004B67 File Offset: 0x00002D67
	public static void onRecieveMsg(Message msg)
	{
		if (Thread.CurrentThread.Name == Main.mainThreadName)
		{
			Session_ME2.messageHandler.onMessage(msg);
		}
		else
		{
			Session_ME2.recieveMsg.addElement(msg);
		}
	}

	// Token: 0x06000180 RID: 384 RVA: 0x0000F084 File Offset: 0x0000D284
	public static void update()
	{
		while (Session_ME2.recieveMsg.size() > 0)
		{
			Message message = (Message)Session_ME2.recieveMsg.elementAt(0);
			if (Controller.isStopReadMessage)
			{
				return;
			}
			if (message == null)
			{
				Session_ME2.recieveMsg.removeElementAt(0);
				return;
			}
			Session_ME2.messageHandler.onMessage(message);
			Session_ME2.recieveMsg.removeElementAt(0);
		}
	}

	// Token: 0x06000181 RID: 385 RVA: 0x00004B9D File Offset: 0x00002D9D
	public void close()
	{
		Session_ME2.cleanNetwork();
	}

	// Token: 0x06000182 RID: 386 RVA: 0x0000F0EC File Offset: 0x0000D2EC
	private static void cleanNetwork()
	{
		Session_ME2.key = null;
		Session_ME2.curR = 0;
		Session_ME2.curW = 0;
		try
		{
			Session_ME2.connected = false;
			Session_ME2.connecting = false;
			if (Session_ME2.sc != null)
			{
				Session_ME2.sc.Close();
				Session_ME2.sc = null;
			}
			if (Session_ME2.dataStream != null)
			{
				Session_ME2.dataStream.Close();
				Session_ME2.dataStream = null;
			}
			if (Session_ME2.dos != null)
			{
				Session_ME2.dos.Close();
				Session_ME2.dos = null;
			}
			if (Session_ME2.dis != null)
			{
				Session_ME2.dis.Close();
				Session_ME2.dis = null;
			}
			Session_ME2.sendThread = null;
			Session_ME2.collectorThread = null;
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00004A87 File Offset: 0x00002C87
	public static int currentTimeMillis()
	{
		return Environment.TickCount;
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00003E95 File Offset: 0x00002095
	public static byte convertSbyteToByte(sbyte var)
	{
		if ((int)var > 0)
		{
			return (byte)var;
		}
		return (byte)((int)var + 256);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x00009180 File Offset: 0x00007380
	public static byte[] convertSbyteToByte(sbyte[] var)
	{
		byte[] array = new byte[var.Length];
		for (int i = 0; i < var.Length; i++)
		{
			if ((int)var[i] > 0)
			{
				array[i] = (byte)var[i];
			}
			else
			{
				array[i] = (byte)((int)var[i] + 256);
			}
		}
		return array;
	}

	// Token: 0x04000145 RID: 325
	protected static Session_ME2 instance = new Session_ME2();

	// Token: 0x04000146 RID: 326
	private static NetworkStream dataStream;

	// Token: 0x04000147 RID: 327
	private static BinaryReader dis;

	// Token: 0x04000148 RID: 328
	private static BinaryWriter dos;

	// Token: 0x04000149 RID: 329
	public static IMessageHandler messageHandler;

	// Token: 0x0400014A RID: 330
	public static bool isMainSession = true;

	// Token: 0x0400014B RID: 331
	private static TcpClient sc;

	// Token: 0x0400014C RID: 332
	public static bool connected;

	// Token: 0x0400014D RID: 333
	public static bool connecting;

	// Token: 0x0400014E RID: 334
	private static Session_ME2.Sender sender = new Session_ME2.Sender();

	// Token: 0x0400014F RID: 335
	public static Thread initThread;

	// Token: 0x04000150 RID: 336
	public static Thread collectorThread;

	// Token: 0x04000151 RID: 337
	public static Thread sendThread;

	// Token: 0x04000152 RID: 338
	public static int sendByteCount;

	// Token: 0x04000153 RID: 339
	public static int recvByteCount;

	// Token: 0x04000154 RID: 340
	private static bool getKeyComplete;

	// Token: 0x04000155 RID: 341
	public static sbyte[] key = null;

	// Token: 0x04000156 RID: 342
	private static sbyte curR;

	// Token: 0x04000157 RID: 343
	private static sbyte curW;

	// Token: 0x04000158 RID: 344
	private static int timeConnected;

	// Token: 0x04000159 RID: 345
	private long lastTimeConn;

	// Token: 0x0400015A RID: 346
	public static string strRecvByteCount = string.Empty;

	// Token: 0x0400015B RID: 347
	public static bool isCancel;

	// Token: 0x0400015C RID: 348
	private string host;

	// Token: 0x0400015D RID: 349
	private int port;

	// Token: 0x0400015E RID: 350
	private long timeWaitConnect;

	// Token: 0x0400015F RID: 351
	public static MyVector recieveMsg = new MyVector();

	// Token: 0x02000029 RID: 41
	public class Sender
	{
		// Token: 0x06000187 RID: 391 RVA: 0x00004BDA File Offset: 0x00002DDA
		public Sender()
		{
			this.sendingMessage = new List<Message>();
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00004BED File Offset: 0x00002DED
		public void AddMessage(Message message)
		{
			this.sendingMessage.Add(message);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000F1A8 File Offset: 0x0000D3A8
		public void run()
		{
			while (Session_ME2.connected)
			{
				try
				{
					if (Session_ME2.getKeyComplete)
					{
						while (this.sendingMessage.Count > 0)
						{
							Message message = this.sendingMessage[0];
							Session_ME2.doSendMessage(message);
							this.sendingMessage.RemoveAt(0);
						}
					}
					try
					{
						Thread.Sleep(5);
					}
					catch (Exception ex)
					{
						Cout.LogError(ex.ToString());
					}
				}
				catch (Exception)
				{
					Res.outz("error send message! ");
				}
			}
		}

		// Token: 0x04000160 RID: 352
		public List<Message> sendingMessage;
	}

	// Token: 0x0200002A RID: 42
	private class MessageCollector
	{
		// Token: 0x0600018B RID: 395 RVA: 0x0000F250 File Offset: 0x0000D450
		public void run()
		{
			try
			{
				while (Session_ME2.connected)
				{
					Message message = this.readMessage();
					if (message == null)
					{
						break;
					}
					try
					{
						if ((int)message.command == -27)
						{
							this.getKey(message);
						}
						else
						{
							Session_ME2.onRecieveMsg(message);
						}
					}
					catch (Exception)
					{
						Cout.println("LOI NHAN  MESS THU 1");
					}
					try
					{
						Thread.Sleep(5);
					}
					catch (Exception)
					{
						Cout.println("LOI NHAN  MESS THU 2");
					}
				}
			}
			catch (Exception ex)
			{
				Debug.Log("error read message!");
				Debug.Log(ex.Message.ToString());
			}
			if (Session_ME2.connected)
			{
				if (Session_ME2.messageHandler != null)
				{
					if (Session_ME2.currentTimeMillis() - Session_ME2.timeConnected > 500)
					{
						Session_ME2.messageHandler.onDisconnected(Session_ME2.isMainSession);
					}
					else
					{
						Session_ME2.messageHandler.onConnectionFail(Session_ME2.isMainSession);
					}
				}
				if (Session_ME2.sc != null)
				{
					Session_ME2.cleanNetwork();
				}
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000F37C File Offset: 0x0000D57C
		private void getKey(Message message)
		{
			try
			{
				sbyte b = message.reader().readSByte();
				Session_ME2.key = new sbyte[(int)b];
				for (int i = 0; i < (int)b; i++)
				{
					Session_ME2.key[i] = message.reader().readSByte();
				}
				for (int j = 0; j < Session_ME2.key.Length - 1; j++)
				{
					sbyte[] key = Session_ME2.key;
					int num = j + 1;
					key[num] = (sbyte)((int)key[num] ^ (int)Session_ME2.key[j]);
				}
				Session_ME2.getKeyComplete = true;
				GameMidlet.IP2 = message.reader().readUTF();
				GameMidlet.PORT2 = message.reader().readInt();
				GameMidlet.isConnect2 = (int)message.reader().readByte() != 0;
				if (Session_ME2.isMainSession && GameMidlet.isConnect2)
				{
					GameCanvas.connect2();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000F474 File Offset: 0x0000D674
		private Message readMessage2(sbyte cmd)
		{
			int num = (int)Session_ME2.readKey(Session_ME2.dis.ReadSByte()) + 128;
			int num2 = (int)Session_ME2.readKey(Session_ME2.dis.ReadSByte()) + 128;
			int num3 = (int)Session_ME2.readKey(Session_ME2.dis.ReadSByte()) + 128;
			int num4 = (num3 * 256 + num2) * 256 + num;
			Cout.LogError("SIZE = " + num4);
			sbyte[] array = new sbyte[num4];
			byte[] array2 = Session_ME2.dis.ReadBytes(num4);
			Buffer.BlockCopy(array2, 0, array, 0, num4);
			Session_ME2.recvByteCount += 5 + num4;
			int num5 = Session_ME2.recvByteCount + Session_ME2.sendByteCount;
			Session_ME2.strRecvByteCount = string.Concat(new object[]
			{
				num5 / 1024,
				".",
				num5 % 1024 / 102,
				"Kb"
			});
			if (Session_ME2.getKeyComplete)
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = Session_ME2.readKey(array[i]);
				}
			}
			return new Message(cmd, array);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000F5B0 File Offset: 0x0000D7B0
		private Message readMessage()
		{
			try
			{
				sbyte b = Session_ME2.dis.ReadSByte();
				if (Session_ME2.getKeyComplete)
				{
					b = Session_ME2.readKey(b);
				}
				if ((int)b == -32 || (int)b == -66 || (int)b == 11 || (int)b == -67 || (int)b == -74 || (int)b == -87)
				{
					return this.readMessage2(b);
				}
				int num;
				if (Session_ME2.getKeyComplete)
				{
					sbyte b2 = Session_ME2.dis.ReadSByte();
					sbyte b3 = Session_ME2.dis.ReadSByte();
					num = (((int)Session_ME2.readKey(b2) & 255) << 8) | ((int)Session_ME2.readKey(b3) & 255);
				}
				else
				{
					sbyte b4 = Session_ME2.dis.ReadSByte();
					sbyte b5 = Session_ME2.dis.ReadSByte();
					num = ((int)b4 & 65280) | ((int)b5 & 255);
				}
				sbyte[] array = new sbyte[num];
				byte[] array2 = Session_ME2.dis.ReadBytes(num);
				Buffer.BlockCopy(array2, 0, array, 0, num);
				Session_ME2.recvByteCount += 5 + num;
				int num2 = Session_ME2.recvByteCount + Session_ME2.sendByteCount;
				Session_ME2.strRecvByteCount = string.Concat(new object[]
				{
					num2 / 1024,
					".",
					num2 % 1024 / 102,
					"Kb"
				});
				if (Session_ME2.getKeyComplete)
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = Session_ME2.readKey(array[i]);
					}
				}
				return new Message(b, array);
			}
			catch (Exception ex)
			{
				Debug.Log(ex.StackTrace.ToString());
			}
			return null;
		}
	}
}
