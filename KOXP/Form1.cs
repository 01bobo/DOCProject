using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using KOXP.Common;
using KOXP.Constants;
using KOXP.Constants.Addresses;
using KOXP.Core;
using KOXP.Core.Processor;
using KOXP.UI;
using KOXP.Win32;

namespace KOXP;

public class Form1 : Form
{
	private TextBox txtTelegramToken;

	private TextBox txtTelegramChatId;

	private CheckBox chkTelegramEnable;

	private Button btnSaveTelegram;

	private TextBox txtCustomPacket;

	private Button btnSendCustomPacket;

	private CheckBox chkAutoWeapon;

	private TextBox txtTargetWeaponId;

	private TextBox txtWeaponDurabilityLimit;

	private CheckBox chkAutoReturn;

	private CheckBox chkAutoBank;

	private TextBox txtBankItems;

	private CheckBox chkAutoMining;

	private CheckBox chkAutoFishing;

	private CheckBox chkAutoUpgrade;

	private TextBox txtUpgradeItemId;

	private TextBox txtTargetGrade;

	private CheckBox chkGemBreak;

	private CheckBox chkPartyCommander;

	private CheckBox chkSlideAttack;

	private TabPage tabSniffer;

	private ListBox lstPackets;

	private CheckBox chkSniff;

	public static Queue<string> WebPacketQueue = new Queue<string>();

	private Button cmdSaveSettings;

	private ListBox lstRoute;

	private Button btnAddRoute;

	private Button btnDeleteRoute;

	private Button btnSaveRoute;

	private GroupBox groupFreeSc;

	private ComboBox cmbFreeSc;

	private Button cmdFreeScBas;

	private const int VK_CAPITAL = 20;

	private List<PRequestList>? timeAfterPartyRequest = new List<PRequestList>
	{
		new PRequestList()
	};

	private (int, int, int)[] totalTimeInfo = new(int, int, int)[1] { (0, 0, 0) };

	private (int, int, int)[] attackTimeInfo = new(int, int, int)[1] { (0, 0, 0) };

	private int currentRouteIndex;

	private IContainer components;

	private ComboBox txtWindowsName;

	private TabControl Menu;

	private TabPage tabGeneral;

	private TabPage tabAttack;

	private GroupBox groupBox1;

	private GroupBox groupTimedSkills;

	private GroupBox groupAttackSkills;

	private Label labelDistance;

	private CheckedListBox lstSkills;

	private TabPage tabProtection;

	private TabPage tabParty;

	private TabPage tabMagicAnvil;

	private NumericUpDown txtAttackRange;

	private Label labelAttackRange;

	private Button btnClear;

	private Button btnDelete;

	private Button btnAdd;

	private CheckedListBox lstSlot;

	private CheckedListBox lstTimedSkills;

	private GroupBox groupProtection;

	private ComboBox cmbPotMp;

	private ComboBox cmbPotHp;

	private NumericUpDown txtMinorHeal;

	private NumericUpDown txtGodModeHp;

	private NumericUpDown txtEscape;

	private NumericUpDown txtPotMp;

	private NumericUpDown txtPotHp;

	private Label label3;

	private Label lblPerMinorHeal;

	private Label labelHp;

	private CheckBox chkPotHp;

	private Label label2;

	private CheckBox chkPotMp;

	private Label label1;

	private CheckBox chkMinorHeal;

	private CheckBox chkGodMode;

	private CheckBox chkEscape;

	private Label label5;

	private NumericUpDown txtGodModeMp;

	private Label txtPerHp;

	private GroupBox groupBox7;

	private CheckBox chkPartyControl;

	private CheckBox chkAutoParty;

	private GroupBox groupBox5;

	private GroupBox groupBox4;

	private CheckBox chkPartySend;

	private Button btnDeletePlayer;

	private Button btnClearPlayerList;

	private Button btnAddNearbyPlayers;

	private Button btnAddPlayerNick;

	private TextBox txtNick;

	private Label label7;

	private CheckedListBox lstPlayers;

	private GroupBox groupBox6;

	private ListBox lstPartyInfo;

	private ComboBox cmbUpgradeSc;

	private Label txtPerMp;

	private Label txtPerExp;

	private GroupBox groupBox3;

	private GroupBox groupBox8;

	private Label label8;

	private Button btnUpgrade;

	private GroupBox groupSupply;

	private CheckBox chkArrow;

	private CheckBox chkWolf;

	private Label label9;

	private NumericUpDown txtUpgMaxDelay;

	private NumericUpDown txtUpgMinDelay;

	private Label lblBetween;

	private CheckBox chkRandom;

	private Label lblUpgDelay;

	private CheckBox chkAlwaysOnTop;

	private GroupBox groupBox10;

	private NumericUpDown txtSellSlot;

	private NumericUpDown txtArrow;

	private NumericUpDown txtWolf;

	private CheckBox chkSellAllItems;

	private CheckBox chkRpr;

	private System.Windows.Forms.Timer timerPotion;

	private System.Windows.Forms.Timer timerSupplyControl;

	private System.Windows.Forms.Timer timerBackToCenter;

	private System.Windows.Forms.Timer timerAttackR;

	private GroupBox groupBox11;

	private Label label13;

	private Label label12;

	private Button btnGo;

	private TextBox txtY;

	private TextBox txtX;

	private Label txtStatus;

	private Button btnInject;

	private CheckBox chkSupplyEnable;

	private Button btnAddNearby;

	private Label lblUpgStatus;

	private System.Windows.Forms.Timer timerParty;

	private ListBox lstPartyPlayers;

	private NumericUpDown txtBook;

	private CheckBox chkBook;

	private GroupBox groupHeal;

	private Label label11;

	private NumericUpDown txtHeal;

	private Label label4;

	private CheckedListBox lstHealSkills;

	private TabPage tabPriestHeal;

	private Button btnHide;

	private NumericUpDown txtTarSelRange;

	private CheckBox chkPk;

	private NumericUpDown txtDelay;

	private Label lblDelay;

	private Label label14;

	private Label label6;

	private CheckBox chkRunToTarget;

	private CheckBox chkAutoZ;

	private Label lblCenterX;

	private CheckBox chkBackToCenter;

	private Label lblCenterY;

	private Button btnSellItems;

	private Label txtAttackTime;

	private Label txtSupplyCount;

	private Label txtTotalTime;

	private Label label17;

	private Label label16;

	private Label label15;

	private Button btnReset;

	private CheckBox chkDebug;

	private ProgressBarEx barExp;

	private ProgressBarEx barMp;

	private ProgressBarEx barHp;

	private TabPage tabPage1;

	private Button btnMs;

	private NumericUpDown numericUpDown1;

	private Label label18;

	private CheckBox chkLoot;

	private CheckBox chkDc;

	private CheckBox chkWh;

	private Button btnEnabled;

	private Button btnStartAttack;

	private Button btnTown;

	public NotifyIcon notifyIcon1;

	private CheckBox checkBox1;

	private CheckBox partydestekchk;

	private TabPage tabPage2;

	private Button button1;

	private GroupBox groupBox2;

	private CheckedListBox lstBuffSc;

	public static bool chkSlideAttackState { get; set; } = true;


	public static string? Job { get; set; }

	public static (string, int, int)[]? attackSkills { get; set; }

	public static (string, int, int, int)[]? timedSkills { get; set; }

	public static (string, int, int, int)[]? healSkills { get; set; }

	public static DateTime waitTimeAfterTrainingAreaReturn { get; set; }

	public static DateTime timeAfterProtectionEvent { get; set; }

	public static DateTime timeAfterHealEvent { get; set; }

	public static DateTime timeAfterPartyHealEvent { get; set; }

	public static DateTime timeAfterTSkillCheck { get; set; }

	public static DateTime timeAfterASkillCheck { get; set; }

	public static DateTime timeAfterRuntoTarget { get; set; }

	public static DateTime timeAfterMinorHeal { get; set; }

	public static DateTime timeAfterEscape { get; set; }

	public static DateTime Delay { get; set; }

	public static int supplyCount { get; set; }

	public static int attackRange { get; set; }

	public static int targetSelectRange { get; set; }

	public static int attackSpeed { get; set; }

	public static int centerX { get; set; }

	public static int centerY { get; set; }

	public Form1()
	{
		InitializeComponent();
		InitializeFreeScUI();
		InitializeRouteUI();
		InitializeSaveButton();
		InitializeSnifferUI();
		InitializeTelegramUI();
		InitializeCustomPacketUI();
		Task.Run(delegate
		{
			RadarEvent();
		});
		Task.Run(delegate
		{
			AutoWeaponSwitcherEvent();
		});
		Task.Run(delegate
		{
			AutoVipBankEvent();
		});
		Task.Run(delegate
		{
			CloudSyncEvent();
		});
	}

	private void InitializeTelegramUI()
	{
		txtTelegramToken = new TextBox();
		txtTelegramToken.Name = "txtTelegramToken";
		txtTelegramChatId = new TextBox();
		txtTelegramChatId.Name = "txtTelegramChatId";
		chkTelegramEnable = new CheckBox();
		chkTelegramEnable.Name = "chkTelegramEnable";
		btnSaveTelegram = new Button();
		btnSaveTelegram.Name = "btnSaveTelegram";
		btnSaveTelegram.Click += BtnSaveTelegram_Click;
		base.Controls.Add(txtTelegramToken);
		base.Controls.Add(txtTelegramChatId);
		base.Controls.Add(chkTelegramEnable);
		base.Controls.Add(btnSaveTelegram);
	}

	private void BtnSaveTelegram_Click(object? sender, EventArgs e)
	{
		TelegramNotifier.BotToken = txtTelegramToken.Text;
		TelegramNotifier.ChatId = txtTelegramChatId.Text;
		TelegramNotifier.IsEnabled = chkTelegramEnable.Checked;
	}

	private void InitializeCustomPacketUI()
	{
		txtCustomPacket = new TextBox();
		txtCustomPacket.Name = "txtCustomPacket";
		btnSendCustomPacket = new Button();
		btnSendCustomPacket.Name = "btnSendCustomPacket";
		btnSendCustomPacket.Click += BtnSendCustomPacket_Click;
		chkAutoWeapon = new CheckBox();
		chkAutoWeapon.Name = "chkAutoWeapon";
		txtTargetWeaponId = new TextBox();
		txtTargetWeaponId.Name = "txtTargetWeaponId";
		txtTargetWeaponId.Text = "0";
		txtWeaponDurabilityLimit = new TextBox();
		txtWeaponDurabilityLimit.Name = "txtWeaponDurabilityLimit";
		txtWeaponDurabilityLimit.Text = "0";
		chkAutoReturn = new CheckBox();
		chkAutoReturn.Name = "chkAutoReturn";
		chkAutoBank = new CheckBox();
		chkAutoBank.Name = "chkAutoBank";
		txtBankItems = new TextBox();
		txtBankItems.Name = "txtBankItems";
		chkAutoMining = new CheckBox();
		chkAutoMining.Name = "chkAutoMining";
		chkAutoFishing = new CheckBox();
		chkAutoFishing.Name = "chkAutoFishing";
		chkAutoUpgrade = new CheckBox();
		chkAutoUpgrade.Name = "chkAutoUpgrade";
		txtUpgradeItemId = new TextBox();
		txtUpgradeItemId.Name = "txtUpgradeItemId";
		txtTargetGrade = new TextBox();
		txtTargetGrade.Name = "txtTargetGrade";
		chkGemBreak = new CheckBox();
		chkGemBreak.Name = "chkGemBreak";
		chkPartyCommander = new CheckBox();
		chkPartyCommander.Name = "chkPartyCommander";
		chkSlideAttack = new CheckBox();
		chkSlideAttack.Name = "chkSlideAttack";
		chkSlideAttack.Checked = true;
		chkSlideAttack.CheckedChanged += delegate
		{
			chkSlideAttackState = chkSlideAttack.Checked;
		};
		base.Controls.Add(txtCustomPacket);
		base.Controls.Add(btnSendCustomPacket);
		base.Controls.Add(chkAutoWeapon);
		base.Controls.Add(txtTargetWeaponId);
		base.Controls.Add(txtWeaponDurabilityLimit);
		base.Controls.Add(chkAutoReturn);
		base.Controls.Add(chkAutoBank);
		base.Controls.Add(txtBankItems);
		base.Controls.Add(chkAutoMining);
		base.Controls.Add(chkAutoFishing);
		base.Controls.Add(chkAutoUpgrade);
		base.Controls.Add(txtUpgradeItemId);
		base.Controls.Add(txtTargetGrade);
		base.Controls.Add(chkGemBreak);
		base.Controls.Add(chkPartyCommander);
		base.Controls.Add(chkSlideAttack);
	}

	private void BtnSendCustomPacket_Click(object? sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(txtCustomPacket.Text))
		{
			AddressHandler.SendPacket(txtCustomPacket.Text);
		}
	}

	private async void RadarEvent()
	{
		DateTime lastMessageTime = DateTime.MinValue;
		try
		{
			while (true)
			{
				if (TelegramNotifier.IsEnabled)
				{
					List<TargetInfo> OutTargetList = new List<TargetInfo>();
					if (Functions.SearchPlayer(ref OutTargetList) > 0)
					{
						foreach (TargetInfo item in OutTargetList)
						{
							if (item.Name != null && (item.Nation == Functions.OppositeRace() || item.Name.ToUpper().Contains("GM") || item.Name.ToUpper().Contains("MOD")) && (DateTime.Now - lastMessageTime).TotalSeconds > 60.0)
							{
								await TelegramNotifier.SendMessageAsync($"\ud83d\udea8 *DİKKAT!* Radara bir oyuncu takıldı!\nİsim: `{item.Name}`\nIrk: `{item.Nation}`\nİşlem: Town atılıyor.");
								AddressHandler.SendPacket("4800");
								lastMessageTime = DateTime.Now;
							}
						}
					}
				}
				await Task.Delay(2000);
			}
		}
		catch
		{
		}
	}

	private async void AutoWeaponSwitcherEvent()
	{
		_ = 2;
		try
		{
			while (true)
			{
				if (chkAutoWeapon.Checked)
				{
					int result = 0;
					int.TryParse(txtWeaponDurabilityLimit.Text, out result);
					int result2 = 0;
					int.TryParse(txtTargetWeaponId.Text, out result2);
					if (result2 > 0)
					{
						int itemId = InventoryFunctions.GetItemId(6);
						if (itemId > 0)
						{
							int itemDurability = InventoryFunctions.GetItemDurability(6);
							if (itemDurability <= result)
							{
								for (int i = 14; i < 42; i++)
								{
									if (InventoryFunctions.GetItemId(i) == result2 && InventoryFunctions.GetItemDurability(i) > result)
									{
										AddressHandler.SendPacket("2701" + Helper.AlignDWORD(result2) + Helper.AlignDWORD(i).Substring(0, 2) + "06");
										if (TelegramNotifier.IsEnabled)
										{
											await TelegramNotifier.SendMessageAsync($"⚔\ufe0f *Silah Değiştirildi!*\nEski silahın durability bittiği için {result2} ID'li silah takıldı.");
										}
										await Task.Delay(5000);
										break;
									}
								}
							}
						}
					}
				}
				await Task.Delay(2000);
			}
		}
		catch
		{
		}
	}

	private void InitializeSnifferUI()
	{
		tabSniffer = new TabPage("Sniffer");
		chkSniff = new CheckBox();
		chkSniff.Text = "Paketleri Dinle (Performansı Düşürür)";
		chkSniff.Dock = DockStyle.Top;
		chkSniff.Checked = false;
		chkSniff.Name = "chkSniff";
		lstPackets = new ListBox();
		lstPackets.Dock = DockStyle.Fill;
		lstPackets.FormattingEnabled = true;
		tabSniffer.Controls.Add(lstPackets);
		tabSniffer.Controls.Add(chkSniff);
		Menu.Controls.Add(tabSniffer);
		Functions.OnPacketLogged += delegate(string packet)
		{
			string packet2 = packet;
			if (TelegramNotifier.IsEnabled && packet2.StartsWith("1102"))
			{
				Task.Run(async delegate
				{
					await TelegramNotifier.SendMessageAsync("\ud83d\udce9 *Yeni PM Geldi!*\nPaket: `" + packet2 + "`");
				});
			}
			if (chkSniff.Checked)
			{
				lock (WebPacketQueue)
				{
					WebPacketQueue.Enqueue(DateTime.Now.ToString("HH:mm:ss.fff") + " -> " + packet2);
					if (WebPacketQueue.Count > 50)
					{
						WebPacketQueue.Dequeue();
					}
				}
			}
			if (chkSniff.Checked && base.IsHandleCreated)
			{
				Invoke(delegate
				{
					if (lstPackets.Items.Count > 500)
					{
						lstPackets.Items.RemoveAt(0);
					}
					lstPackets.Items.Add(DateTime.Now.ToString("HH:mm:ss.fff") + " -> " + packet2);
					lstPackets.TopIndex = lstPackets.Items.Count - 1;
				});
			}
		};
	}

	private void InitializeSaveButton()
	{
		btnTown.Visible = false;
		cmdSaveSettings = new Button();
		cmdSaveSettings.Text = "Ayarları Kaydet";
		cmdSaveSettings.Location = btnTown.Location;
		cmdSaveSettings.Size = btnTown.Size;
		cmdSaveSettings.Click += cmdSaveSettings_Click;
		base.Controls.Add(cmdSaveSettings);
	}

	private void InitializeRouteUI()
	{
		GroupBox groupBox = new GroupBox();
		groupBox.Text = "Rota Sistemi";
		groupBox.Location = new Point(200, 120);
		groupBox.Size = new Size(180, 160);
		lstRoute = new ListBox();
		lstRoute.Location = new Point(10, 20);
		lstRoute.Size = new Size(160, 80);
		btnAddRoute = new Button();
		btnAddRoute.Text = "Koordinat Ekle";
		btnAddRoute.Location = new Point(10, 95);
		btnAddRoute.Size = new Size(75, 22);
		btnAddRoute.Click += btnAddRoute_Click;
		btnDeleteRoute = new Button();
		btnDeleteRoute.Text = "Seçiliyi Sil";
		btnDeleteRoute.Location = new Point(95, 95);
		btnDeleteRoute.Size = new Size(75, 22);
		btnDeleteRoute.Click += btnDeleteRoute_Click;
		btnSaveRoute = new Button();
		btnSaveRoute.Text = "Rotayı Kaydet";
		btnSaveRoute.Location = new Point(10, 120);
		btnSaveRoute.Size = new Size(160, 22);
		btnSaveRoute.Click += btnSaveRoute_Click;
		groupBox.Controls.Add(lstRoute);
		groupBox.Controls.Add(btnAddRoute);
		groupBox.Controls.Add(btnDeleteRoute);
		groupBox.Controls.Add(btnSaveRoute);
		tabGeneral.Controls.Add(groupBox);
	}

	private void btnAddRoute_Click(object? sender, EventArgs e)
	{
		int x = CharFunctions.GetX();
		int y = CharFunctions.GetY();
		if (x > 0 && y > 0)
		{
			lstRoute.Items.Add($"{x},{y}");
		}
	}

	private void btnDeleteRoute_Click(object? sender, EventArgs e)
	{
		if (lstRoute.SelectedIndex != -1)
		{
			lstRoute.Items.RemoveAt(lstRoute.SelectedIndex);
		}
	}

	private void btnSaveRoute_Click(object? sender, EventArgs e)
	{
		SaveSettings();
	}

	private string GetIniPath()
	{
		int num = 0;
		try
		{
			num = CharFunctions.GetId();
		}
		catch
		{
		}
		return Application.StartupPath + "\\Config" + num + ".ini";
	}

	private void cmdSaveSettings_Click(object? sender, EventArgs e)
	{
		SaveSettings();
	}

	private void SaveSettings()
	{
		string iniPath = GetIniPath();
		Win32Api.WritePrivateProfileString("GENERAL", "AutoZ", chkAutoZ.Checked.ToString(), iniPath);
		Win32Api.WritePrivateProfileString("GENERAL", "BackToCenter", chkBackToCenter.Checked.ToString(), iniPath);
		Win32Api.WritePrivateProfileString("GENERAL", "FreeSc", cmbFreeSc.SelectedIndex.ToString(), iniPath);
		Win32Api.WritePrivateProfileString("ROUTE", "Count", lstRoute.Items.Count.ToString(), iniPath);
		for (int i = 0; i < lstRoute.Items.Count; i++)
		{
			Win32Api.WritePrivateProfileString("ROUTE", "Point" + i, lstRoute.Items[i].ToString() ?? "", iniPath);
		}
		MessageBox.Show("Ayarlar başarıyla kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void LoadSettings()
	{
		string iniPath = GetIniPath();
		StringBuilder stringBuilder = new StringBuilder(255);
		Win32Api.GetPrivateProfileString("GENERAL", "AutoZ", "False", stringBuilder, 255, iniPath);
		chkAutoZ.Checked = bool.Parse(stringBuilder.ToString());
		Win32Api.GetPrivateProfileString("GENERAL", "BackToCenter", "False", stringBuilder, 255, iniPath);
		chkBackToCenter.Checked = bool.Parse(stringBuilder.ToString());
		Win32Api.GetPrivateProfileString("GENERAL", "FreeSc", "0", stringBuilder, 255, iniPath);
		if (int.TryParse(stringBuilder.ToString(), out var result) && result >= 0 && result < cmbFreeSc.Items.Count)
		{
			cmbFreeSc.SelectedIndex = result;
		}
		Win32Api.GetPrivateProfileString("ROUTE", "Count", "0", stringBuilder, 255, iniPath);
		if (!int.TryParse(stringBuilder.ToString(), out var result2))
		{
			return;
		}
		lstRoute.Items.Clear();
		for (int i = 0; i < result2; i++)
		{
			Win32Api.GetPrivateProfileString("ROUTE", "Point" + i, "", stringBuilder, 255, iniPath);
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				lstRoute.Items.Add(stringBuilder.ToString());
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		base.Opacity = 0.0;
		base.ShowInTaskbar = false;
		base.Location = new Point(-10000, -10000);
		try
		{
			LoadSettings();
		}
		catch
		{
		}
	}

	private void InitializeFreeScUI()
	{
		groupFreeSc = new GroupBox();
		groupFreeSc.Text = "Free Scler";
		groupFreeSc.Location = new Point(10, 120);
		groupFreeSc.Size = new Size(180, 85);
		cmbFreeSc = new ComboBox();
		cmbFreeSc.Location = new Point(10, 20);
		cmbFreeSc.Size = new Size(160, 20);
		cmbFreeSc.Items.AddRange(new object[21]
		{
			"492027", "491063", "492023", "500066", "500332", "492033", "492024", "510544", "500342", "500343",
			"500271", "7EA107", "500095", "500096", "500125", "500093", "500094", "500287", "500545", "490076",
			"490084"
		});
		cmbFreeSc.SelectedIndex = 0;
		cmdFreeScBas = new Button();
		cmdFreeScBas.Text = "Bas";
		cmdFreeScBas.Location = new Point(10, 50);
		cmdFreeScBas.Size = new Size(160, 25);
		cmdFreeScBas.Click += cmdFreeScBas_Click;
		groupFreeSc.Controls.Add(cmbFreeSc);
		groupFreeSc.Controls.Add(cmdFreeScBas);
		tabGeneral.Controls.Add(groupFreeSc);
	}

	private void cmdFreeScBas_Click(object? sender, EventArgs e)
	{
		if (cmbFreeSc.SelectedItem != null)
		{
			string s = cmbFreeSc.SelectedItem.ToString() ?? "";
			if (!long.TryParse(s, out var result))
			{
				result = long.Parse(s, NumberStyles.HexNumber);
			}
			CkillBas(result);
		}
	}

	private void CkillBas(long NeBascan)
	{
		string text = Helper.AlignDWORD(CharFunctions.GetId());
		string packet = "3103" + Helper.AlignDWORD(NeBascan) + text + text + "00000000000000000000000000";
		AddressHandler.SendPacket(packet);
	}

	[DllImport("user32.dll")]
	private static extern short GetKeyState(int nVirtKey);

	private void txtWindowsName_DropDown(object sender, EventArgs e)
	{
		txtWindowsName.Items.Clear();
		Process[] processesByName = Process.GetProcessesByName("KnightOnLine");
		for (int i = 0; i < processesByName.Length; i++)
		{
			txtWindowsName.Items.Add(processesByName[i].MainWindowTitle);
		}
	}

	private void chkAlwaysOnTop_CheckedChanged(object sender, EventArgs e)
	{
		if (chkAlwaysOnTop.Checked)
		{
			Win32Api.SetWindowPos(new IntPtr(base.Handle.ToInt32()), new IntPtr(-1), base.Left, base.Top, base.Width, base.Height, 2u);
		}
		else
		{
			Win32Api.SetWindowPos(new IntPtr(base.Handle.ToInt32()), new IntPtr(-2), base.Left, base.Top, base.Width, base.Height, 2u);
		}
	}

	private void chkWh_CheckedChanged(object sender, EventArgs e)
	{
		CharFunctions.Wallhack(chkWh.Checked);
	}

	private void chkLoot_CheckedChanged(object sender, EventArgs e)
	{
		if (chkLoot.Checked)
		{
			Functions.Oreads(Enable: true);
		}
		else
		{
			Functions.Oreads(Enable: false);
		}
	}

	private void btnLoot_Click(object sender, EventArgs e)
	{
		AddressHandler.SendPacket("1F0103" + Helper.AlignDWORD(InventoryFunctions.GetItemId(41)) + Helper.AlignDWORD(27L).Substring(0, 2) + Helper.AlignDWORD(35L).Substring(0, 2));
		AddressHandler.SendPacket("6A02");
	}

	private void btnMs_Click(object sender, EventArgs e)
	{
		Functions.GetMonsterStones();
	}

	private void btnClear_Click(object sender, EventArgs e)
	{
		if (lstSlot.Items.Count > 0)
		{
			lstSlot.Items.Clear();
			return;
		}
		notifyIcon1.Visible = true;
		notifyIcon1.ShowBalloonTip(3000, "Silme hatasi.", "Hedef listesi bos.", ToolTipIcon.Info);
		notifyIcon1.Visible = true;
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		if (lstSlot.SelectedItems.Count > 0)
		{
			lstSlot.Items.RemoveAt(lstSlot.SelectedIndex);
			return;
		}
		notifyIcon1.Visible = true;
		notifyIcon1.ShowBalloonTip(3000, "Silinecek mob ismi secilmedi.", "Hedef listesinden mob ismi secilmedi.", ToolTipIcon.Info);
		notifyIcon1.Visible = true;
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = CharFunctions.TargetName();
		if (text != "" && !lstSlot.Items.Contains(text))
		{
			lstSlot.Items.Add(text);
			return;
		}
		notifyIcon1.Visible = true;
		notifyIcon1.ShowBalloonTip(3000, "Mob secilmedi.", "Hedef listesine eklemek icin lutfen oyundan mobu seciniz.", ToolTipIcon.Info);
		notifyIcon1.Visible = true;
	}

	private void btnAddNearby_Click(object sender, EventArgs e)
	{
		List<TargetInfo> OutTargetList = new List<TargetInfo>();
		if (chkPk.Checked)
		{
			if (Functions.SearchPlayer(ref OutTargetList) <= 0)
			{
				return;
			}
			OutTargetList.ForEach(delegate(TargetInfo x)
			{
				if (x.Base > 0 && x.Name != null && x.Nation == Functions.OppositeRace() && !lstSlot.Items.Contains(x.Name))
				{
					lstSlot.Items.Add(x.Name);
				}
			});
		}
		else
		{
			if (Functions.SearchMob(ref OutTargetList) <= 0)
			{
				return;
			}
			OutTargetList.ForEach(delegate(TargetInfo x)
			{
				if (x.Base > 0 && x.Name != null && x.Nation == 0 && !lstSlot.Items.Contains(x.Name))
				{
					lstSlot.Items.Add(x.Name);
				}
			});
		}
	}

	private void txtTarSelRange_ValueChanged(object sender, EventArgs e)
	{
		targetSelectRange = (int)txtTarSelRange.Value;
	}

	private void txtAttackRange_ValueChanged(object sender, EventArgs e)
	{
		attackRange = (int)txtAttackRange.Value;
	}

	private void chkBackToCenter_CheckedChanged(object sender, EventArgs e)
	{
		if (chkBackToCenter.Checked && Functions.GetAction() == Functions.EAction.Attack)
		{
			timerBackToCenter.Enabled = true;
		}
		else
		{
			timerBackToCenter.Enabled = false;
		}
	}

	private async void btnGo_Click(object sender, EventArgs e)
	{
		try
		{
			int.TryParse(txtX.Text, out var result);
			int.TryParse(txtY.Text, out var result2);
			await Functions.GoToTarget(result, result2);
		}
		catch
		{
		}
	}

	private async void timerBackToCenter_Tick(object sender, EventArgs e)
	{
		if (Functions.GetAction() == Functions.EAction.Attack && (Functions.Distance(CharFunctions.GetX(), CharFunctions.GetY(), centerX, centerY) > targetSelectRange || Functions.Distance(CharFunctions.TargetX(), CharFunctions.TargetY(), centerX, centerY) > targetSelectRange + 5) && !(await Functions.GoToTarget(centerX, centerY)))
		{
			Functions.SelectTarget(0);
		}
	}

	private async void AutoVipBankEvent()
	{
		try
		{
			while (true)
			{
				if (chkAutoBank.Checked && btnStartAttack.Text.Equals("Atak durdur"))
				{
					int num = InventoryFunctions.CheckInventorySpace();
					if (num <= 2)
					{
						string[] targetItems = (from s in txtBankItems.Text.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
							select s.Trim()).ToArray();
						InventoryFunctions.MoveItemsToVip(targetItems);
					}
				}
				await Task.Delay(5000);
			}
		}
		catch
		{
		}
	}

	private async void CloudSyncEvent()
	{
		await CloudManager.FetchPointersFromCloud();
		while (true)
		{
			await CloudManager.SendCloudHeartbeat();
			await Task.Delay(5000);
		}
	}

	private async void AutoTownEvent()
	{
		try
		{
			while (true)
			{
				if (!CharFunctions.AmIStealth() && CharFunctions.GetHp() != 0)
				{
					for (int i = 0; i < lstBuffSc.CheckedItems.Count; i++)
					{
						Skills.BuffSC(lstBuffSc.GetItemText(lstBuffSc.CheckedItems[i]));
					}
					if (totalTimeInfo[0].Item3 >= 59)
					{
						totalTimeInfo[0].Item3 = 0;
						totalTimeInfo[0].Item2++;
					}
					else
					{
						totalTimeInfo[0].Item3++;
					}
					if (totalTimeInfo[0].Item2 >= 59)
					{
						totalTimeInfo[0].Item2 = 0;
						totalTimeInfo[0].Item1++;
					}
					txtTotalTime.Text = $"{totalTimeInfo[0].Item1} s : {totalTimeInfo[0].Item2} dk : {totalTimeInfo[0].Item3} sn";
					if (Functions.GetAction() == Functions.EAction.Attack)
					{
						if (attackTimeInfo[0].Item3 >= 59)
						{
							attackTimeInfo[0].Item3 = 0;
							attackTimeInfo[0].Item2++;
						}
						else
						{
							attackTimeInfo[0].Item3++;
						}
						if (attackTimeInfo[0].Item2 >= 59)
						{
							attackTimeInfo[0].Item2 = 0;
							attackTimeInfo[0].Item1++;
						}
						txtAttackTime.Text = $"{attackTimeInfo[0].Item1} s : {attackTimeInfo[0].Item2} dk : {attackTimeInfo[0].Item3} sn";
					}
					txtSupplyCount.Text = $"{supplyCount}";
				}
				await Task.Delay(1000);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception)
		{
		}
	}

	private async void BuffSCEvent()
	{
		try
		{
			while (true)
			{
				if (!CharFunctions.AmIStealth() && CharFunctions.GetHp() != 0)
				{
					for (int i = 0; i < lstBuffSc.CheckedItems.Count; i++)
					{
						Skills.BuffSC(lstBuffSc.GetItemText(lstBuffSc.CheckedItems[i]));
					}
					if (totalTimeInfo[0].Item3 >= 59)
					{
						totalTimeInfo[0].Item3 = 0;
						totalTimeInfo[0].Item2++;
					}
					else
					{
						totalTimeInfo[0].Item3++;
					}
					if (totalTimeInfo[0].Item2 >= 59)
					{
						totalTimeInfo[0].Item2 = 0;
						totalTimeInfo[0].Item1++;
					}
					txtTotalTime.Text = $"{totalTimeInfo[0].Item1} s : {totalTimeInfo[0].Item2} dk : {totalTimeInfo[0].Item3} sn";
					if (Functions.GetAction() == Functions.EAction.Attack)
					{
						if (attackTimeInfo[0].Item3 >= 59)
						{
							attackTimeInfo[0].Item3 = 0;
							attackTimeInfo[0].Item2++;
						}
						else
						{
							attackTimeInfo[0].Item3++;
						}
						if (attackTimeInfo[0].Item2 >= 59)
						{
							attackTimeInfo[0].Item2 = 0;
							attackTimeInfo[0].Item1++;
						}
						txtAttackTime.Text = $"{attackTimeInfo[0].Item1} s : {attackTimeInfo[0].Item2} dk : {attackTimeInfo[0].Item3} sn";
					}
					txtSupplyCount.Text = $"{supplyCount}";
				}
				await Task.Delay(1000);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception)
		{
		}
	}

	private async void timerSupplyControl_Tick(object sender, EventArgs e)
	{
		if (Functions.GetAction() == Functions.EAction.Attack && DateTime.Now > waitTimeAfterTrainingAreaReturn && ((chkSellAllItems.Checked && InventoryFunctions.InventoryIsFull()) || (chkRpr.Checked && Functions.NeedRPR()) || (chkArrow.Checked && Functions.NeedSupply(Id.Arrow)) || (chkWolf.Checked && Functions.NeedSupply(Id.Wolf)) || (chkBook.Checked && Functions.NeedSupply(Id.Book))))
		{
			Functions.SetAction(Functions.EAction.Supplying);
			await MakeASupply();
		}
	}

	public static async Task<int> NearbyNpcBase()
	{
		List<TargetInfo> OutTargetList = new List<TargetInfo>();
		if (Functions.SearchMob(ref OutTargetList) > 0)
		{
			TargetInfo targetInfo = OutTargetList.FindAll((TargetInfo x) => x.Name != null && x.Name.Contains("Sundries")).FirstOrDefault();
			if (targetInfo != null)
			{
				return targetInfo.Base;
			}
		}
		await Task.Delay(100);
		return -1;
	}

	public async Task MakeASupply()
	{
		int trainingAreaX = CharFunctions.GetX();
		int trainingAreaY = CharFunctions.GetY();
		bool flag = false;
		switch (CharFunctions.GetZoneId())
		{
		case 11:
			flag = true;
			break;
		case 12:
			flag = true;
			break;
		case 71:
			flag = true;
			break;
		case 72:
			flag = true;
			break;
		}
		if (flag)
		{
			AddressHandler.SendPacket("4800");
		}
		txtStatus.ForeColor = Color.Red;
		txtStatus.Text = "Tedarik icin gidiliyor.";
		await Task.Delay(2000);
		int num;
		while (true)
		{
			num = await NearbyNpcBase();
			if (num != -1)
			{
				break;
			}
			await Task.Delay(1);
		}
		int npcId = CharFunctions.GetTargetId(num);
		int npcX = CharFunctions.GetTargetX(num);
		int npcY = CharFunctions.GetTargetY(num);
		while (Functions.GetAction() == Functions.EAction.Supplying)
		{
			if (txtStatus.Text == "Tedarik icin gidiliyor." && await Functions.GoToTarget(npcX, npcY))
			{
				txtStatus.Text = "Tedarik islemi basladi.";
				if (chkRpr.Checked)
				{
					await Functions.GetMyItemsRepair(npcId);
				}
				if (chkSellAllItems.Checked)
				{
					for (int i = 14; i < 42; i++)
					{
						if (InventoryFunctions.GetItemId(i) != 0 && InventoryFunctions.GetItemId(i) != Id.Book && InventoryFunctions.GetItemId(i) != Id.Arrow && InventoryFunctions.GetItemId(i) != Id.Wolf && InventoryFunctions.GetItemId(i) != 379021000 && InventoryFunctions.GetItemId(i) != 379025000 && InventoryFunctions.GetItemId(i) != 111110001 && InventoryFunctions.GetItemId(i) != 111210001 && InventoryFunctions.GetItemId(i) != 156210000)
						{
							await Functions.SellItem(InventoryFunctions.GetItemId(i), npcId, InventoryFunctions.CheckItemCount(i), i, 50);
						}
					}
					AddressHandler.SendPacket("6A02");
				}
				if (chkArrow.Checked)
				{
					int buyPacketEnd = 0;
					if (CharFunctions.GetZoneId() == Id.KarusEslant)
					{
						buyPacketEnd = 250;
					}
					await Functions.BuyItems(Id.Arrow, npcId, int.Parse(txtArrow.Text) - InventoryFunctions.CheckItemCount(InventoryFunctions.GetInventoryItemSlot(Id.Arrow)), 0, buyPacketEnd);
				}
				if (chkWolf.Checked && InventoryFunctions.CheckItemCount(InventoryFunctions.GetInventoryItemSlot(Id.Wolf)) < (int)txtWolf.Value)
				{
					await Functions.BuyItems(Id.Wolf, npcId, (int)txtWolf.Value - InventoryFunctions.CheckItemCount(InventoryFunctions.GetInventoryItemSlot(Id.Wolf)), 7, 125);
				}
				if (chkBook.Checked && InventoryFunctions.CheckItemCount(InventoryFunctions.GetInventoryItemSlot(Id.Book)) < (int)txtBook.Value)
				{
					await Functions.BuyItems(Id.Book, npcId, (int)txtBook.Value - InventoryFunctions.CheckItemCount(InventoryFunctions.GetInventoryItemSlot(Id.Book)), 6, 11);
				}
				supplyCount++;
				txtStatus.Text = "Slota gidiliyor.";
			}
			if (txtStatus.Text == "Slota gidiliyor." && await Functions.GoToTarget(trainingAreaX, trainingAreaY))
			{
				await Task.Delay(250);
				Functions.SetAction(Functions.EAction.Attack);
				txtStatus.ForeColor = Color.Green;
				txtStatus.Text = "OK";
				waitTimeAfterTrainingAreaReturn = DateTime.Now.AddMilliseconds(45000.0);
			}
		}
		await Task.CompletedTask;
	}

	private async void InfoEvent()
	{
		_ = 1;
		try
		{
			while (true)
			{
				CharFunctions.UpdateCache();
				int value = CharFunctions.GetHp() * 100 / CharFunctions.GetMaxHp();
				int value2 = CharFunctions.GetMp() * 100 / CharFunctions.GetMaxMp();
				float num = CharFunctions.GetExp() * 100f / CharFunctions.GetMaxExp();
				barHp.Value = value;
				barMp.Value = value2;
				barExp.Value = Convert.ToInt32(num);
				txtPerHp.Text = $"%{value}";
				txtPerMp.Text = $"%{value2}";
				txtPerExp.Text = $"%{num:N2}";
				if (CharFunctions.GetHp() == 0 && chkAutoReturn != null && chkAutoReturn.Checked && txtStatus.Text != "Slota gidiliyor." && txtStatus.Text != "Tedarik icin gidiliyor.")
				{
					AddressHandler.SendPacket("1200");
					await Task.Delay(2000);
					Functions.SetAction(Functions.EAction.Supplying);
					txtStatus.Text = "Tedarik icin gidiliyor.";
				}
				if (CharFunctions.DC() && chkDc.Checked)
				{
					txtStatus.Text = "Disconnect - " + DateTime.Now.ToString("MM/dd/ HH:mm:ss");
					txtStatus.ForeColor = Color.Red;
					Functions.Disconnect();
				}
				await Task.Delay(10);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception)
		{
		}
	}

	private async void timerAttackR_Tick(object sender, EventArgs e)
	{
		if (Functions.GetAction() == Functions.EAction.Attack)
		{
			int targetId = CharFunctions.GetTargetId();
			if (targetId > 0)
			{
				AddressHandler.SendPacket("080101" + Helper.AlignDWORD(targetId).Substring(0, 4) + "FF0000000000");
			}
		}
		await Task.CompletedTask;
	}

	private void timerPotion_Tick(object sender, EventArgs e)
	{
		if (chkPotHp.Checked && CharFunctions.GetHp() < CharFunctions.GetMaxHp() * int.Parse(txtPotHp.Text) / 100)
		{
			Functions.PotionHP(pet: false);
		}
		if (chkPotMp.Checked && CharFunctions.GetMp() < CharFunctions.GetMaxMp() * int.Parse(txtPotMp.Text) / 100)
		{
			Functions.PotionMP(pet: false);
		}
	}

	public void CheckBoxControls()
	{
		if (chkLoot.Checked)
		{
			Functions.Oreads(Enable: true);
		}
		else
		{
			Functions.Oreads(Enable: false);
		}
	}

	private void JobControl()
	{
		if (Job != null)
		{
			chkMinorHeal.Visible = false;
			txtMinorHeal.Visible = false;
			lblPerMinorHeal.Visible = false;
			switch (Job)
			{
			case "Rogue":
				attackRange = 50;
				targetSelectRange = 50;
				attackSpeed = 1250;
				chkMinorHeal.Visible = true;
				txtMinorHeal.Visible = true;
				lblPerMinorHeal.Visible = true;
				break;
			case "Mage":
				attackRange = 35;
				targetSelectRange = 35;
				attackSpeed = 950;
				break;
			case "Warrior":
				attackRange = 10;
				targetSelectRange = 40;
				attackSpeed = 900;
				break;
			case "Priest":
				attackRange = 10;
				targetSelectRange = 40;
				attackSpeed = 900;
				break;
			}
			txtAttackRange.Value = attackRange;
			txtTarSelRange.Value = targetSelectRange;
			txtDelay.Value = attackSpeed;
			timerAttackR.Interval = attackSpeed / 3 + attackSpeed;
		}
	}

	public void LoadSkills()
	{
		lstBuffSc.Items.Clear();
		lstBuffSc.Items.AddRange(new object[1] { "Hyper Noah" });
		string text = CharFunctions.GetClass().ToString();
		if (Job == null)
		{
			return;
		}
		if (Job.Equals("Rogue"))
		{
			attackSkills = new(string, int, int)[32]
			{
				("Super Archer", 0, 0),
				("Archery", 0, 0),
				("Through Shot", 0, 0),
				("Fire Arrow", 3, 3),
				("Poison Arrow", 3, 3),
				("Multiple Shot", 0, 0),
				("Guided Arrow", 0, 0),
				("Perfect Shot", 0, 0),
				("Fire Shot", 4, 4),
				("Poison Shot", 4, 4),
				("Arc Shot", 0, 0),
				("Explosive Shot", 4, 4),
				("Counter Strike", 60, 60),
				("Arrow Shower", 0, 0),
				("Shadow Shot", 0, 0),
				("Shadow Hunter", 0, 0),
				("Ice Shot", 6, 6),
				("Lightning Shot", 6, 6),
				("Dark Pursuer", 0, 0),
				("Blow Arrow", 0, 0),
				("Blinding Strafe", 60, 60),
				("Stroke", 0, 0),
				("Stab", 6, 6),
				("Stab2", 6, 6),
				("Jab", 6, 6),
				("Pierce", 11, 11),
				("Shock", 6, 6),
				("Thrust", 11, 11),
				("Cut", 6, 6),
				("Spike", 12, 12),
				("Blody Beast", 6, 6),
				("Blinding", 60, 60)
			};
			timedSkills = new(string, int, int, int)[9]
			{
				("Sprint", 6, 6, int.Parse(text + "001")),
				("Wolf", 0, 0, int.Parse(text + "030")),
				("Swift", 0, 0, int.Parse(text + "010")),
				("Light Feet", 10, 10, int.Parse(text + "725")),
				("Evade", 30, 30, int.Parse(text + "710")),
				("Safely", 30, 30, int.Parse(text + "730")),
				("Scaled Skin", 30, 30, int.Parse(text + "760")),
				("Lupin Eyes", 9, 9, int.Parse(text + "735")),
				("Hide", 6, 6, int.Parse(text + "700"))
			};
		}
		if (Job.Equals("Warrior"))
		{
			attackSkills = new(string, int, int)[22]
			{
				("Stroke", 0, 0),
				("Slash", 3, 3),
				("Crash", 3, 3),
				("Piercing", 3, 3),
				("Hash", 3, 3),
				("Hoodwink", 0, 0),
				("Shear", 3, 3),
				("Pierce", 0, 0),
				("Leg Cutting", 5, 5),
				("Carving", 0, 0),
				("Sever", 3, 3),
				("Prick", 0, 0),
				("Multiple Shock", 3, 3),
				("Cleave", 0, 0),
				("Mangling", 0, 0),
				("Thrust", 0, 0),
				("Sword Aura", 0, 0),
				("Sword Dancing", 0, 0),
				("Howling Sword", 1, 1),
				("Blooding", 21, 21),
				("Hell Blade", 1, 1),
				("Provoke", 15, 15)
			};
			timedSkills = new(string, int, int, int)[2]
			{
				("Sprint", 6, 6, int.Parse(text + "002")),
				("Defence", 10, 10, int.Parse(text + "007"))
			};
		}
		if (Job.Equals("Mage"))
		{
			attackSkills = new(string, int, int)[60]
			{
				("Stroke(1)", 1, 1),
				("Flash(1)", 5, 5),
				("Shiver(3)", 4, 4),
				("Flame(5)", 4, 4),
				("Cold Wave(7)", 4, 4),
				("Spark(9)", 4, 4),
				("Burn(3)", 1, 1),
				("Blaze(9)", 6, 6),
				("Fire Ball(15)", 5, 5),
				("Ignition(18)", 1, 1),
				("Fire Spear(27)", 5, 5),
				("Fire Burst(33)", 1, 1),
				("Fire Blast(35)", 5, 5),
				("Hell Fire(39)", 5, 5),
				("Fire Blade(42)", 0, 0),
				("Specter Of Fire(43)", 1, 1),
				("Inferno(45)", 16, 16),
				("Pillar Of Fire(51)", 6, 6),
				("Manes Of Fire(56)", 1, 1),
				("Fire Impact(57)", 21, 21),
				("Super Nova(60)", 16, 16),
				("Incineration(70)", 21, 21),
				("Meteor Fall(70)", 18, 18),
				("Fire Staff(72)", 0, 0),
				("Freeze(3)", 1, 1),
				("Chill(9)", 6, 6),
				("Ice Arrow(15)", 5, 5),
				("Solid(18)", 1, 1),
				("Ice Orb(27)", 6, 6),
				("Ice Burst(33)", 1, 1),
				("Ice Blast(35)", 5, 5),
				("Frostbite(39)", 5, 5),
				("Frozen Blade(42)", 0, 0),
				("Specter of Ice(43)", 1, 1),
				("Blizzard(45)", 16, 16),
				("Ice Comet(51)", 6, 6),
				("Manes of Ice(56)", 1, 1),
				("Ice Impact(57)", 21, 21),
				("Frost Nova(60)", 16, 16),
				("Prismatic(70)", 21, 21),
				("Ice Storm(70)", 18, 18),
				("Ice Staff(72)", 0, 0),
				("Charge(3)", 1, 1),
				("Counter Spell(9)", 5, 5),
				("Lightning(15)", 5, 5),
				("Static Hemisphere(18)", 1, 1),
				("Thunder(27)", 5, 5),
				("Thunder Burst(33)", 1, 1),
				("Thunder Blast(35)", 5, 5),
				("Discharge(39)", 5, 5),
				("Charged Blade(42)", 0, 0),
				("Specter of Thunder(43)", 1, 1),
				("Thundercloud(45)", 16, 16),
				("Static Orb(51)", 6, 6),
				("Manes of Thunder(56)", 1, 1),
				("Thunder Impact(57)", 21, 21),
				("Static Nova(60)", 16, 16),
				("Stun Cloud(70)", 21, 21),
				("Chain Lightning(70)", 18, 18),
				("Light Staff(72)", 0, 0)
			};
		}
		if (Job.Equals("Priest"))
		{
			attackSkills = new(string, int, int)[16]
			{
				("Stroke", 0, 0),
				("Holy Attack", 0, 0),
				("Collision", 0, 0),
				("Wrath", 0, 0),
				("Tilt", 0, 0),
				("Shuddering", 0, 0),
				("Wield", 0, 0),
				("Bloody", 0, 0),
				("Ruin", 2, 2),
				("Harsh", 2, 2),
				("Raving Edge", 2, 2),
				("Hellish", 3, 3),
				("Collapse", 3, 3),
				("Hades", 3, 3),
				("Judgment", 0, 0),
				("Helis", 0, 0)
			};
			timedSkills = new(string, int, int, int)[1] { ("Prayer of God's Power", 6, 6, int.Parse(text + "020")) };
			healSkills = new(string, int, int, int)[18]
			{
				("Minor Healing", 0, 0, int.Parse(text + "500")),
				("Light Restore", 0, 0, int.Parse(text + "503")),
				("Healing", 0, 0, int.Parse(text + "509")),
				("Restore", 0, 0, int.Parse(text + "512")),
				("Major Healing", 0, 0, int.Parse(text + "518")),
				("Major Restore", 0, 0, int.Parse(text + "521")),
				("Great Healing", 0, 0, int.Parse(text + "527")),
				("Great Restore", 0, 0, int.Parse(text + "530")),
				("Massive Healing", 0, 0, int.Parse(text + "536")),
				("Massive Restore", 0, 0, int.Parse(text + "539")),
				("Superior Healing", 0, 0, int.Parse(text + "545")),
				("Superior Restore", 0, 0, int.Parse(text + "548")),
				("Complete Healing", 6, 6, int.Parse(text + "554")),
				("Group Massive Healing", 6, 6, int.Parse(text + "557")),
				("Group Complete Healing", 7, 7, int.Parse(text + "560")),
				("Critical Restore", 0, 0, int.Parse(text + "570")),
				("Past Recovery", 0, 0, int.Parse(text + "575")),
				("Past Restore", 120, 120, int.Parse(text + "580"))
			};
			lstHealSkills.Items.Clear();
			for (int i = 0; i < healSkills.Length; i++)
			{
				lstHealSkills.Items.AddRange(new object[1] { healSkills[i].Item1 });
			}
		}
		if (attackSkills == null)
		{
			return;
		}
		lstSkills.Items.Clear();
		for (int j = 0; j < attackSkills.Length; j++)
		{
			lstSkills.Items.AddRange(new object[1] { attackSkills[j].Item1 });
		}
		if (timedSkills != null)
		{
			lstTimedSkills.Items.Clear();
			for (int k = 0; k < timedSkills.Length; k++)
			{
				lstTimedSkills.Items.AddRange(new object[1] { timedSkills[k].Item1 });
			}
		}
	}

	private async void TargetSearchAndSelect()
	{
		_ = 2;
		try
		{
			while (true)
			{
				if (Functions.GetAction() == Functions.EAction.Attack && chkAutoZ.Checked)
				{
					int Base = 0;
					if (CharFunctions.GetTargetId() > 0)
					{
						Base = Functions.GetTargetBase(CharFunctions.GetTargetId());
						if (Base > 0 && CharFunctions.GetTargetHealth(Base) <= 0)
						{
							Functions.KillCount++;
							Functions.SelectTarget(0);
							continue;
						}
						if (chkPk.Checked)
						{
							if (Functions.IsSelectableTargetPk(Base))
							{
								Functions.SelectTarget(CharFunctions.GetTargetId());
							}
						}
						else if (!Functions.IsSelectableTarget(Base))
						{
							Functions.SelectTarget(CharFunctions.GetTargetId());
						}
					}
					else
					{
						List<TargetInfo> OutTargetList = new List<TargetInfo>();
						if (chkPk.Checked)
						{
							Functions.SearchPlayer(ref OutTargetList);
						}
						else
						{
							Functions.SearchMob(ref OutTargetList);
						}
						if (OutTargetList.Count == 0)
						{
							Functions.SelectTarget(0);
							if (lstRoute.Items.Count > 0)
							{
								if (currentRouteIndex >= lstRoute.Items.Count)
								{
									currentRouteIndex = 0;
								}
								string[] array = lstRoute.Items[currentRouteIndex].ToString().Split(',');
								if (array.Length == 2)
								{
									int num = int.Parse(array[0]);
									int num2 = int.Parse(array[1]);
									double num3 = Math.Sqrt(Math.Pow(CharFunctions.GetX() - num, 2.0) + Math.Pow(CharFunctions.GetY() - num2, 2.0));
									if (num3 < 2.0)
									{
										currentRouteIndex++;
									}
									else
									{
										Functions.GoToTarget(num, num2);
									}
								}
							}
							else if (chkBackToCenter.Checked)
							{
								double num4 = Math.Sqrt(Math.Pow(CharFunctions.GetX() - centerX, 2.0) + Math.Pow(CharFunctions.GetY() - centerY, 2.0));
								if (num4 > 2.0)
								{
									Functions.GoToTarget(centerX, centerY);
								}
							}
							await Task.Delay(100);
						}
						else if (lstSlot.CheckedItems.Count > 0 && chkBackToCenter.Checked)
						{
							TargetInfo targetInfo = (from x in OutTargetList.FindAll((TargetInfo x) => x.Name != null && Functions.IsSelectableTargetCenter(x.Base) && lstSlot.CheckedItems.Contains(x.Name))
								group x by Math.Pow(CharFunctions.GetX() - x.X, 2.0) + Math.Pow(CharFunctions.GetY() - x.Y, 2.0) into x
								orderby x.Key
								select x).FirstOrDefault()?.FirstOrDefault();
							if (targetInfo != null)
							{
								Functions.SelectTarget(targetInfo.Id);
							}
						}
						else if (lstSlot.CheckedItems.Count > 0 && !chkBackToCenter.Checked)
						{
							TargetInfo targetInfo2 = (from x in OutTargetList.FindAll((TargetInfo x) => x.Name != null && lstSlot.CheckedItems.Contains(x.Name) && Functions.IsSelectableTarget(x.Base))
								group x by Math.Pow(CharFunctions.GetX() - x.X, 2.0) + Math.Pow(CharFunctions.GetY() - x.Y, 2.0) into x
								orderby x.Key
								select x).FirstOrDefault()?.FirstOrDefault();
							if (targetInfo2 != null)
							{
								Functions.SelectTarget(targetInfo2.Id);
							}
						}
						else if (lstSlot.CheckedItems.Count == 0 && chkBackToCenter.Checked)
						{
							TargetInfo targetInfo3 = (from x in OutTargetList.FindAll((TargetInfo x) => Functions.IsSelectableTargetCenter(x.Base))
								group x by Math.Pow(CharFunctions.GetX() - x.X, 2.0) + Math.Pow(CharFunctions.GetY() - x.Y, 2.0) into x
								orderby x.Key
								select x).FirstOrDefault()?.FirstOrDefault();
							if (targetInfo3 != null)
							{
								Functions.SelectTarget(targetInfo3.Id);
							}
						}
						else if (lstSlot.CheckedItems.Count == 0 && !chkBackToCenter.Checked)
						{
							TargetInfo targetInfo4 = (from x in OutTargetList.FindAll((TargetInfo x) => Functions.IsSelectableTarget(x.Base))
								group x by Math.Pow(CharFunctions.GetX() - x.X, 2.0) + Math.Pow(CharFunctions.GetY() - x.Y, 2.0) into x
								orderby x.Key
								select x).FirstOrDefault()?.FirstOrDefault();
							if (targetInfo4 != null)
							{
								Functions.SelectTarget(targetInfo4.Id);
							}
						}
					}
					if (DateTime.Now > timeAfterRuntoTarget && Functions.GetMoveType() == Functions.CharMoveType.Moving)
					{
						if (Functions.IsSelectableTarget(Base))
						{
							await Functions.GoToTarget(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base));
						}
						timeAfterRuntoTarget = DateTime.Now.AddMilliseconds(50.0);
					}
				}
				await Task.Delay(1);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception)
		{
		}
	}

	private async void TimedSkillEvent()
	{
		try
		{
			while (true)
			{
				if (timedSkills != null && !CharFunctions.AmIStealth() && CharFunctions.GetHp() != 0)
				{
					string text = "";
					if (DateTime.Now >= timeAfterTSkillCheck)
					{
						text = ChoosenTimedSkill(lstTimedSkills, timedSkills);
						timeAfterTSkillCheck = DateTime.Now.AddMilliseconds(200.0);
					}
					if (text != "" && btnEnabled.Text.Equals("Devre disi"))
					{
						Functions.UseSkillWhileWalking();
						Skills.UseTimedSkill(text);
					}
				}
				await Task.Delay(1);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception)
		{
		}
	}

	private static string ChoosenTimedSkill(CheckedListBox SkillList, (string, int, int, int)[] Skills)
	{
		int num = -1;
		int num2 = 0;
		while (true)
		{
			if (num2 < SkillList.Items.Count)
			{
				if (SkillList.GetItemChecked(num2))
				{
					if (Skills[num2].Item2 >= Skills[num2].Item3 && !SkillFunctions.SkillOverlap(Skills[num2].Item1) && !SkillFunctions.IsSkillInUsed(Skills[num2].Item4))
					{
						num = num2;
						Skills[num].Item2 = 0;
						break;
					}
					Skills[num2].Item2++;
				}
				else
				{
					Skills[num2].Item2++;
				}
				num2++;
				continue;
			}
			if (num != -1)
			{
				break;
			}
			return "";
		}
		return Skills[num].Item1;
	}

	private static string ChoosenAttackSkill(CheckedListBox SkillList, (string, int, int)[] Skills)
	{
		int num = -1;
		int num2 = 0;
		while (true)
		{
			if (num2 < SkillList.Items.Count)
			{
				if (SkillList.GetItemChecked(num2))
				{
					if (Skills[num2].Item2 >= Skills[num2].Item3)
					{
						num = num2;
						break;
					}
					Skills[num2].Item2++;
				}
				else
				{
					Skills[num2].Item2++;
				}
				num2++;
				continue;
			}
			if (num != -1)
			{
				break;
			}
			return "";
		}
		int mobBase = Functions.GetMobBase(CharFunctions.GetTargetId());
		if (Functions.IsAttackableTarget(mobBase))
		{
			try
			{
				Skills[num].Item2 = 0;
			}
			catch
			{
				return "";
			}
		}
		try
		{
			return Skills[num].Item1;
		}
		catch
		{
			return "";
		}
	}

	public async void AttackEvent()
	{
		_ = 1;
		try
		{
			while (true)
			{
				if (checkBox1.Checked)
				{
					bool flag = (GetKeyState(20) & 1) != 0;
					if (flag)
					{
						Functions.SetAction(Functions.EAction.Attack);
						btnStartAttack.Text = "Atak durdur";
						btnStartAttack.ForeColor = Color.Red;
						timerBackToCenter.Enabled = chkBackToCenter.Checked;
						centerX = CharFunctions.GetX();
						centerY = CharFunctions.GetY();
						lblCenterX.Text = centerX.ToString();
						lblCenterY.Text = centerY.ToString();
						TimeReset(All: false);
						if (CharFunctions.GetJob() == "Warrior" || CharFunctions.GetJob() == "Priest")
						{
							timerAttackR.Enabled = true;
						}
					}
					else if (!flag)
					{
						Functions.SetAction(Functions.EAction.None);
						btnStartAttack.Text = "Atak baslat";
						btnStartAttack.ForeColor = Color.Green;
						timerBackToCenter.Enabled = false;
						timerAttackR.Enabled = false;
					}
				}
				if (attackSkills != null && !CharFunctions.AmIStealth() && CharFunctions.GetHp() != 0)
				{
					string text = "";
					if (DateTime.Now >= timeAfterASkillCheck)
					{
						text = ChoosenAttackSkill(lstSkills, attackSkills);
						timeAfterASkillCheck = DateTime.Now.AddMilliseconds(1000.0);
					}
					if (Functions.GetAction() == Functions.EAction.Attack && text != "")
					{
						await MakeAttack(text, CharFunctions.GetTargetId());
					}
				}
				await Task.Delay(1);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception)
		{
		}
	}

	private async void ProtectionEvent()
	{
		_ = 3;
		try
		{
			while (true)
			{
				if (!CharFunctions.AmIStealth() && CharFunctions.GetHp() != 0)
				{
					if (chkGodMode.Checked && DateTime.Now >= timeAfterProtectionEvent)
					{
						if ((decimal)CharFunctions.GetHp() <= (decimal)CharFunctions.GetMaxHp() * txtGodModeHp.Value / 100m || (decimal)CharFunctions.GetMp() <= (decimal)CharFunctions.GetMaxMp() * txtGodModeMp.Value / 100m)
						{
							AddressHandler.SendPacket("3106" + Helper.AlignDWORD(500033L).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "000000000000000000000000000000000000000000000000");
							AddressHandler.SendPacket("3103" + Helper.AlignDWORD(500033L).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000000");
						}
						timeAfterProtectionEvent = DateTime.Now.AddMilliseconds(500.0);
					}
					if (chkMinorHeal.Checked && DateTime.Now >= timeAfterMinorHeal)
					{
						if (CharFunctions.GetHp() <= CharFunctions.GetMaxHp() * (int)txtMinorHeal.Value / 100 && CharFunctions.GetMp() > 50)
						{
							Skills.MinorHeal();
						}
						timeAfterMinorHeal = DateTime.Now.AddMilliseconds((double)numericUpDown1.Value);
					}
					if (chkEscape.Checked && CharFunctions.GetHp() <= CharFunctions.GetMaxHp() * (int)txtEscape.Value / 100)
					{
						AddressHandler.SendPacket("3103" + Helper.AlignDWORD(490360L).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000000");
						await Task.Delay(10);
						AddressHandler.SendPacket("3106" + Helper.AlignDWORD(490360L).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "000000000000000000000000000000000000000000000000");
						await Task.Delay(10);
						AddressHandler.SendPacket("1200");
						await Task.Delay(1000);
					}
				}
				await Task.Delay(1);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception)
		{
		}
	}

	private static int ChoosenHealSkill(CheckedListBox SkillList, (string, int, int, int)[] Skills)
	{
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < SkillList.Items.Count; i++)
		{
			if (SkillList.GetItemChecked(i))
			{
				if (Skills[i].Item2 >= Skills[i].Item3 && Skills[i].Item2 >= num2 && !SkillFunctions.SkillOverlap(Skills[i].Item1) && !SkillFunctions.IsSkillInUsed(Skills[i].Item4))
				{
					num = i;
					num2 = Skills[i].Item2;
					Skills[num].Item2 = 0;
				}
				else
				{
					Skills[i].Item2++;
				}
			}
			else
			{
				Skills[i].Item2++;
			}
		}
		if (num == -1)
		{
			return -1;
		}
		try
		{
			return Skills[num].Item4;
		}
		catch
		{
			return -1;
		}
	}

	public async void PriestPartyHealEvent()
	{
		_ = 1;
		try
		{
			while (true)
			{
				if (DateTime.Now >= timeAfterPartyHealEvent)
				{
					if (healSkills == null)
					{
						break;
					}
					int cHealSkill = ChoosenHealSkill(lstHealSkills, healSkills);
					if (partydestekchk.Checked)
					{
						for (int i = 0; i <= CharFunctions.GetPartyCount() - 1; i++)
						{
							if (cHealSkill != -1 && CharFunctions.GetPartyUserHp(i) <= CharFunctions.GetPartyUserMaxHp(i) * (int)txtHeal.Value / 100)
							{
								Functions.UseSkillWhileWalking();
								await Skills.UseHealPartySkill(cHealSkill, CharFunctions.GetPartyUserId(i));
								timeAfterPartyHealEvent = DateTime.Now.AddMilliseconds(1350.0);
							}
						}
					}
				}
				await Task.Delay(1);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception)
		{
		}
	}

	public async void PriestHealEvent()
	{
		_ = 1;
		try
		{
			while (true)
			{
				if (DateTime.Now >= timeAfterHealEvent)
				{
					if (healSkills == null)
					{
						break;
					}
					int num = ChoosenHealSkill(lstHealSkills, healSkills);
					if (num != -1 && CharFunctions.GetHp() <= CharFunctions.GetMaxHp() * (int)txtHeal.Value / 100)
					{
						if (partydestekchk.Checked)
						{
							break;
						}
						Functions.UseSkillWhileWalking();
						await Skills.UseHealSkill(num);
					}
					timeAfterHealEvent = DateTime.Now.AddMilliseconds(1000.0);
				}
				await Task.Delay(1);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception)
		{
		}
	}

	public static async Task<bool> MakeAttack(string Skill, int TargetId)
	{
		if (CharFunctions.AmIStealth() || CharFunctions.GetHp() == 0)
		{
			return false;
		}
		Functions.UseSkillWhileWalking();
		switch (Job)
		{
		case "Rogue":
			await Skills.RogueAttack(Skill, TargetId);
			return true;
		case "Mage":
			await Skills.MageAttack(Skill, TargetId);
			return true;
		case "Warrior":
			await Skills.WarriorAttack(Skill, TargetId);
			return true;
		case "Priest":
			await Skills.PriestAttack(Skill, TargetId);
			return true;
		default:
			return false;
		}
	}

	private async void StartKoxp()
	{
		Functions.Bypass();
		if (CharFunctions.GetId() != 0)
		{
			btnInject.Text = "Yenile";
			supplyCount = 0;
			txtTotalTime.Text = "0";
			txtAttackTime.Text = "0";
			txtStatus.Text = "OK";
			txtStatus.ForeColor = Color.Green;
			Text = "[" + CharFunctions.GetName() + "]";
			Job = CharFunctions.GetJob();
			LoadSkills();
			JobControl();
			Functions.DisableDeathEffect();
			AttackEvent();
			TargetSearchAndSelect();
			TimedSkillEvent();
			ProtectionEvent();
			Functions.SpeedHackAction();
			BuffSCEvent();
			InfoEvent();
			if (Job.Equals("Priest"))
			{
				PriestHealEvent();
				PriestPartyHealEvent();
			}
		}
		else
		{
			notifyIcon1.Visible = true;
			notifyIcon1.ShowBalloonTip(3000, "Hata.", "Pointer hatasi, oyuna baglanamadi.", ToolTipIcon.Error);
			notifyIcon1.Visible = false;
		}
		await Task.CompletedTask;
	}

	private void btnInject_Click(object sender, EventArgs e)
	{
		if (btnInject.Text.Equals("Yenile"))
		{
			Application.Restart();
		}
		if (KOXP.Constants.Handle.AttachProccess(txtWindowsName.Text))
		{
			StartKoxp();
			return;
		}
		notifyIcon1.Visible = true;
		notifyIcon1.ShowBalloonTip(3000, "Handle hatasi.", "Koxp oyuna baglanamadi.", ToolTipIcon.Error);
		notifyIcon1.Visible = false;
	}

	private void btnStartAttack_Click(object sender, EventArgs e)
	{
		if (btnStartAttack.Text.Equals("Atak baslat"))
		{
			Functions.SetAction(Functions.EAction.Attack);
			btnStartAttack.Text = "Atak durdur";
			btnStartAttack.ForeColor = Color.Red;
			timerBackToCenter.Enabled = chkBackToCenter.Checked;
			centerX = CharFunctions.GetX();
			centerY = CharFunctions.GetY();
			lblCenterX.Text = centerX.ToString();
			lblCenterY.Text = centerY.ToString();
			TimeReset(All: false);
			if (CharFunctions.GetJob() == "Warrior" || CharFunctions.GetJob() == "Priest")
			{
				timerAttackR.Enabled = true;
			}
		}
		else
		{
			Functions.SetAction(Functions.EAction.None);
			btnStartAttack.Text = "Atak baslat";
			btnStartAttack.ForeColor = Color.Green;
			timerBackToCenter.Enabled = false;
			timerAttackR.Enabled = false;
		}
	}

	private void TimeReset(bool All)
	{
		attackTimeInfo = new(int, int, int)[1] { (0, 0, 0) };
		txtAttackTime.Text = "0 s : 0 dk : 0 sn";
		supplyCount = 0;
		if (All)
		{
			totalTimeInfo = new(int, int, int)[1] { (0, 0, 0) };
		}
	}

	private void btnTown_Click(object sender, EventArgs e)
	{
		AddressHandler.SendPacket("4800");
	}

	private void btnEnabled_Click(object sender, EventArgs e)
	{
		if (btnEnabled.Text.Equals("Etkinlestir"))
		{
			btnEnabled.Text = "Devre disi";
			btnEnabled.ForeColor = Color.Red;
		}
		else
		{
			btnEnabled.Text = "Etkinlestir";
			btnEnabled.ForeColor = Color.Green;
		}
	}

	private void cmbPotHp_DropDown(object sender, EventArgs e)
	{
		cmbPotHp.Items.Clear();
		if (Functions.ServerName == "avci")
		{
			cmbPotHp.Items.Add("5000");
			cmbPotHp.Items.Add("500");
		}
		else
		{
			cmbPotHp.Items.Add("Premium 5000");
			cmbPotHp.Items.Add("Premium 500");
		}
	}

	private void cmbPotMp_DropDown(object sender, EventArgs e)
	{
		cmbPotMp.Items.Clear();
		if (Functions.ServerName == "avci")
		{
			cmbPotMp.Items.Add("5000");
			cmbPotMp.Items.Add("500");
		}
		else
		{
			cmbPotMp.Items.Add("Premium 5000");
			cmbPotMp.Items.Add("Premium 500");
		}
	}

	private void chkPotHp_CheckedChanged(object sender, EventArgs e)
	{
		timerPotion.Enabled = chkPotHp.Checked || chkPotMp.Checked;
	}

	private void chkPotMp_CheckedChanged(object sender, EventArgs e)
	{
		timerPotion.Enabled = chkPotHp.Checked || chkPotMp.Checked;
	}

	private void chkSupplyEnable_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSupplyEnable.Checked && CharFunctions.GetZoneId() != Id.KarusEslant && chkSupplyEnable.Checked && CharFunctions.GetZoneId() != Id.ElmoradEslant && chkSupplyEnable.Checked && CharFunctions.GetZoneId() != Id.RonarkLand && chkSupplyEnable.Checked && CharFunctions.GetZoneId() != Id.Ardream)
		{
			chkSupplyEnable.Checked = false;
			MessageBox.Show("Karakter uygun bolgede degil.");
			return;
		}
		foreach (Control control in groupSupply.Controls)
		{
			if (control is CheckBox && control != chkSupplyEnable)
			{
				((CheckBox)control).Enabled = chkSupplyEnable.Checked;
			}
			else if (control is NumericUpDown)
			{
				((NumericUpDown)control).Enabled = chkSupplyEnable.Checked;
			}
		}
		timerSupplyControl.Enabled = chkSupplyEnable.Checked;
	}

	private async void btnUpgrade_Click(object sender, EventArgs e)
	{
		await UpgradeItems();
	}

	private async void GetFindUpgradeSC()
	{
		cmbUpgradeSc.Items.Clear();
		string item = "";
		List<int> list = new List<int>
		{
			379221000, 379205000, 379016000, 379021000, 379025000, 379022000, 379030000, 379031000, 379032000, 379033000,
			379214000, 379208000, 379211000
		};
		for (int i = 14; i < 42; i++)
		{
			if (list.Contains(InventoryFunctions.GetItemId(i)))
			{
				switch (InventoryFunctions.GetItemId(i))
				{
				case 379221000:
					item = "Upgrade Scroll (Low Class item)";
					break;
				case 379205000:
					item = "Upgrade Scroll (Middle Class item)";
					break;
				case 379016000:
					item = "Upgrade Scroll";
					break;
				case 379021000:
					item = "Blessed Upgrade Scroll";
					break;
				case 379025000:
					item = "Blessed Elemental Scroll";
					break;
				case 379022000:
					item = "Blessed Enchant Scroll(STR)";
					break;
				case 379030000:
					item = "Blessed Enchant Scroll(HP)";
					break;
				case 379031000:
					item = "Blessed Enchant Scroll(DEX)";
					break;
				case 379032000:
					item = "Blessed Enchant Scroll(INT)";
					break;
				case 379033000:
					item = "Blessed Enchant Scroll(MAGIC)";
					break;
				case 379214000:
					item = "Elemental Scroll (Middle Class item)";
					break;
				case 379208000:
					item = "Enchant Scroll(HP) (Middle Class item)";
					break;
				case 379211000:
					item = "Enchant Scroll(MAGIC) (Middle Class item)";
					break;
				}
				cmbUpgradeSc.Items.Add(item);
			}
		}
		await Task.CompletedTask;
	}

	public async Task UpgradeItems()
	{
		int UpgradeSCID = 0;
		Random random = new Random();
		switch (cmbUpgradeSc.Text)
		{
		case "Upgrade Scroll (Low Class item)":
			UpgradeSCID = 379221000;
			break;
		case "Upgrade Scroll (Middle Class item)":
			UpgradeSCID = 379205000;
			break;
		case "Upgrade Scroll":
			UpgradeSCID = 379016000;
			break;
		case "Blessed Upgrade Scroll":
			UpgradeSCID = 379021000;
			break;
		case "Blessed Elemental Scroll":
			UpgradeSCID = 379025000;
			break;
		case "Blessed Enchant Scroll(STR)":
			UpgradeSCID = 379022000;
			break;
		case "Blessed Enchant Scroll(HP)":
			UpgradeSCID = 379030000;
			break;
		case "Blessed Enchant Scroll(DEX)":
			UpgradeSCID = 379031000;
			break;
		case "Blessed Enchant Scroll(INT)":
			UpgradeSCID = 379032000;
			break;
		case "Blessed Enchant Scroll(MAGIC)":
			UpgradeSCID = 379033000;
			break;
		case "Elemental Scroll (Middle Class item)":
			UpgradeSCID = 379214000;
			break;
		case "Enchant Scroll(HP) (Middle Class item)":
			UpgradeSCID = 379208000;
			break;
		case "Enchant Scroll(MAGIC) (Middle Class item)":
			UpgradeSCID = 379211000;
			break;
		}
		int UpgradeSCSlot = InventoryFunctions.GetInventoryItemSlot(UpgradeSCID);
		int UpgradeSCCount = InventoryFunctions.CheckItemCount(UpgradeSCSlot);
		if (UpgradeSCCount == 0 || cmbUpgradeSc.Text == null)
		{
			notifyIcon1.Visible = true;
			notifyIcon1.ShowBalloonTip(3500, "Upgrade hatasi", "Yukseltme parsomeni envanterde degil veya yukseltme parsomeni secili degil.", ToolTipIcon.Warning);
			await Task.Delay(3500);
			notifyIcon1.Visible = false;
			return;
		}
		if (txtUpgMaxDelay.Value <= txtUpgMinDelay.Value && txtUpgMaxDelay.Enabled)
		{
			txtUpgMaxDelay.Value += 1m;
		}
		for (int i = 14; i < 42; i++)
		{
			int itemId = InventoryFunctions.GetItemId(i);
			int inventoryItemSlotFast = InventoryFunctions.GetInventoryItemSlotFast(itemId, i);
			if (inventoryItemSlotFast != -1 && inventoryItemSlotFast != UpgradeSCSlot && itemId > 100000000 && itemId < 370000000)
			{
				lblUpgStatus.ForeColor = Color.Black;
				lblUpgStatus.Text = "Yukseltme islemi devam ediyor...";
				AddressHandler.SendPacket("5B0201CCAF0000" + Helper.AlignDWORD(itemId) + Helper.AlignDWORD(inventoryItemSlotFast - 14).Substring(0, 2) + Helper.AlignDWORD(UpgradeSCID) + Helper.AlignDWORD(UpgradeSCSlot - 14).Substring(0, 2) + "00000000FF00000000FF00000000FF00000000FF00000000FF00000000FF00000000FF00000000FF");
				UpgradeSCCount--;
				if (UpgradeSCCount == 0)
				{
					break;
				}
				if (!chkRandom.Checked)
				{
					await Task.Delay((int)txtUpgMinDelay.Value);
					lblUpgDelay.Text = $"Delay: {txtUpgMinDelay.Value}";
				}
				else
				{
					int randomNum = random.Next((int)txtUpgMinDelay.Value, (int)txtUpgMaxDelay.Value);
					await Task.Delay(randomNum);
					lblUpgDelay.Text = $"Delay: {randomNum}";
				}
			}
		}
		lblUpgStatus.ForeColor = Color.Red;
		lblUpgStatus.Text = "Upgrade tamamlandi.";
		await Task.CompletedTask;
	}

	private void cmbUpgradeSc_DropDown(object sender, EventArgs e)
	{
		GetFindUpgradeSC();
	}

	private void chkRandom_CheckedChanged(object sender, EventArgs e)
	{
		lblBetween.Enabled = chkRandom.Checked;
		txtUpgMaxDelay.Enabled = chkRandom.Checked;
	}

	private void timerParty_Tick(object sender, EventArgs e)
	{
		if (chkPartySend.Checked)
		{
			if (timeAfterPartyRequest == null)
			{
				return;
			}
			for (int i = 0; i < lstPlayers.Items.Count; i++)
			{
				if (lstPlayers.GetItemChecked(i))
				{
					if (!Functions.IsPartyMember(timeAfterPartyRequest[i].Nick) && timeAfterPartyRequest[i].Second >= 13)
					{
						Functions.SendParty(timeAfterPartyRequest[i].Nick);
						lstPartyInfo.Items.Add(timeAfterPartyRequest[i].Nick + " | " + DateTime.Now.ToString("HH:mm:ss"));
						lstPartyInfo.TopIndex = lstPartyInfo.Items.Count - 1;
						timeAfterPartyRequest[i].Second = 0;
					}
					timeAfterPartyRequest[i].Second++;
				}
			}
		}
		if (chkAutoParty.Checked && CharFunctions.GetPartyCount() == 0 && CharFunctions.MssgBxOnTheScreen())
		{
			AddressHandler.SendPacket("2F0201");
		}
		if (chkPartyControl.Checked && CharFunctions.GetPartyCount() == 0)
		{
			Functions.Disconnect();
			txtStatus.Text = "Party bozuldugu icin oyun kapatildi";
			txtStatus.ForeColor = Color.Red;
		}
		lstPartyPlayers.Items.Clear();
		for (int j = 0; j <= CharFunctions.GetPartyCount() - 1; j++)
		{
			lstPartyPlayers.Items.Add(CharFunctions.GetPartyName(j));
		}
		if (lstPartyInfo.Items.Count > 100)
		{
			lstPartyInfo.Items.Clear();
		}
	}

	private void btnAddNearbyPlayers_Click(object sender, EventArgs e)
	{
		lstPlayers.Items.Clear();
		timeAfterPartyRequest?.Clear();
		List<TargetInfo> OutTargetList = new List<TargetInfo>();
		if (Functions.SearchPlayer(ref OutTargetList) > 0)
		{
			OutTargetList.ForEach(delegate(TargetInfo x)
			{
				if (x.Base > 0 && x.Name != null)
				{
					lstPlayers.Items.Add(x.Name);
				}
			});
		}
		for (int i = 0; i < lstPlayers.Items.Count; i++)
		{
			if (timeAfterPartyRequest != null)
			{
				timeAfterPartyRequest.Add(new PRequestList
				{
					Nick = $"{lstPlayers.Items[i]}",
					Second = 13
				});
			}
		}
	}

	private void btnAddPlayerNick_Click(object sender, EventArgs e)
	{
		if (!txtNick.Text.Equals("") && !lstPlayers.Items.Contains(txtNick.Text))
		{
			lstPlayers.Items.Add(txtNick.Text);
		}
		if (timeAfterPartyRequest != null)
		{
			timeAfterPartyRequest.Add(new PRequestList
			{
				Nick = txtNick.Text,
				Second = 13
			});
		}
	}

	private void btnClearPlayerList_Click(object sender, EventArgs e)
	{
		lstPlayers.Items.Clear();
		if (timeAfterPartyRequest != null)
		{
			timeAfterPartyRequest.Clear();
		}
	}

	private void btnDeletePlayer_Click(object sender, EventArgs e)
	{
		if (timeAfterPartyRequest != null)
		{
			timeAfterPartyRequest.RemoveAt(lstPlayers.SelectedIndex);
			if (lstPlayers.SelectedItems.Count > 0)
			{
				lstPlayers.Items.RemoveAt(lstPlayers.SelectedIndex);
			}
		}
	}

	private void chkPartySend_CheckedChanged(object sender, EventArgs e)
	{
		if (chkPartySend.Checked || chkAutoParty.Checked || chkPartyControl.Checked)
		{
			timerParty.Enabled = true;
		}
		else
		{
			timerParty.Enabled = false;
		}
	}

	private void chkAutoParty_CheckedChanged(object sender, EventArgs e)
	{
		if (chkPartySend.Checked || chkAutoParty.Checked || chkPartyControl.Checked)
		{
			timerParty.Enabled = true;
		}
		else
		{
			timerParty.Enabled = false;
		}
	}

	private void chkPartyControl_CheckedChanged(object sender, EventArgs e)
	{
		if (CharFunctions.GetPartyCount() == 0 && chkPartyControl.Checked)
		{
			chkPartyControl.Checked = false;
			MessageBox.Show("Partiye girdikten sonra aktiflestirin.");
		}
		else if (chkPartySend.Checked || chkAutoParty.Checked || chkPartyControl.Checked)
		{
			timerParty.Enabled = true;
		}
		else
		{
			timerParty.Enabled = false;
		}
	}

	private void txtDelay_ValueChanged(object sender, EventArgs e)
	{
		attackSpeed = (int)txtDelay.Value;
		timerAttackR.Interval = attackSpeed / 3 + attackSpeed;
	}

	private async Task NotifyInfo()
	{
		if (chkRunToTarget.Checked)
		{
			Functions.SetMoveType(Functions.CharMoveType.Moving);
			if (lstSkills.CheckedItems.Contains("Super Archer") || lstSkills.CheckedItems.Contains("Super Archer+"))
			{
				notifyIcon1.Visible = true;
				notifyIcon1.ShowBalloonTip(3500, "Super Archer", "Super archer acikken moba kosamak dc edebilir.", ToolTipIcon.Warning);
				notifyIcon1.Visible = false;
			}
		}
		else
		{
			Functions.SetMoveType(Functions.CharMoveType.Nonmoving);
		}
		await Task.CompletedTask;
	}

	private void chkRunToTarget_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
	}

	private void lstSkills_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		Show();
		notifyIcon1.Visible = false;
	}

	private void btnHide_Click(object sender, EventArgs e)
	{
		Hide();
		if (CharFunctions.GetName() != "")
		{
			notifyIcon1.Text = CharFunctions.GetName();
		}
		notifyIcon1.Visible = true;
	}

	private void notifyIcon1_MouseClick(object sender, MouseEventArgs e)
	{
		Show();
		notifyIcon1.Visible = false;
	}

	private void notifyIcon1_BalloonTipShown(object sender, EventArgs e)
	{
	}

	private void notifyIcon1_BalloonTipClosed(object sender, EventArgs e)
	{
	}

	private void Form1_Load(object sender, EventArgs e)
	{
	}

	private async void btnSellItems_Click(object sender, EventArgs e)
	{
		int Base;
		while (true)
		{
			Base = await NearbyNpcBase();
			if (Base != -1)
			{
				break;
			}
			await Task.Delay(1);
		}
		if (!(await Functions.GoToTarget(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base))))
		{
			return;
		}
		int npcId = CharFunctions.GetTargetId(Base);
		for (int i = 14; i < 42; i++)
		{
			if (InventoryFunctions.GetItemId(i) != 0 && InventoryFunctions.GetItemId(i) != Id.Book && InventoryFunctions.GetItemId(i) != Id.Arrow && InventoryFunctions.GetItemId(i) != Id.Wolf && InventoryFunctions.GetItemId(i) != 379021000 && InventoryFunctions.GetItemId(i) != 379025000 && InventoryFunctions.GetItemId(i) != 111110001 && InventoryFunctions.GetItemId(i) != 111210001 && InventoryFunctions.GetItemId(i) != 156210000)
			{
				await Functions.SellItem(InventoryFunctions.GetItemId(i), npcId, InventoryFunctions.CheckItemCount(i), i, 50);
			}
		}
	}

	private void txtAttackTime_Click(object sender, EventArgs e)
	{
	}

	private void btnReset_Click(object sender, EventArgs e)
	{
		TimeReset(All: true);
	}

	private void chkDebug_CheckedChanged(object sender, EventArgs e)
	{
		if (chkDebug.Checked)
		{
			Functions.DEBUG = true;
		}
		else
		{
			Functions.DEBUG = false;
		}
	}

	private void lstBuffSc_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void chkRunToTarget_CheckStateChanged(object sender, EventArgs e)
	{
		IsItRunningTheTarget();
	}

	private void IsItRunningTheTarget()
	{
		if (chkRunToTarget.CheckState == CheckState.Checked)
		{
			Functions.SetMoveType(Functions.CharMoveType.Moving);
		}
		else if (chkRunToTarget.CheckState == CheckState.Indeterminate)
		{
			Functions.SetMoveType(Functions.CharMoveType.SecurityBalloon);
		}
		else
		{
			Functions.SetMoveType(Functions.CharMoveType.Nonmoving);
		}
	}

	private void numericUpDown1_ValueChanged(object sender, EventArgs e)
	{
		numericUpDown1.Minimum = 1m;
		numericUpDown1.Maximum = 1000m;
	}

	private void btnStartAttack_Click_1(object sender, EventArgs e)
	{
		if (btnStartAttack.Text.Equals("Atak baslat"))
		{
			Functions.SetAction(Functions.EAction.Attack);
			btnStartAttack.Text = "Atak durdur";
			btnStartAttack.ForeColor = Color.Red;
			timerBackToCenter.Enabled = chkBackToCenter.Checked;
			string text = Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4);
			string text2 = Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "001")).Substring(0, 8);
			AddressHandler.SendPacket("3101" + text2 + text + "FFFFFFFF0000000000000070000000000");
			centerX = CharFunctions.GetX();
			centerY = CharFunctions.GetY();
			lblCenterX.Text = centerX.ToString();
			lblCenterY.Text = centerY.ToString();
			TimeReset(All: false);
			if (CharFunctions.GetJob() == "Warrior" || CharFunctions.GetJob() == "Priest")
			{
				timerAttackR.Enabled = true;
			}
		}
		else
		{
			Functions.SetAction(Functions.EAction.None);
			btnStartAttack.Text = "Atak baslat";
			btnStartAttack.ForeColor = Color.Green;
			timerBackToCenter.Enabled = false;
			timerAttackR.Enabled = false;
		}
	}

	private void btnEnabled_Click_1(object sender, EventArgs e)
	{
		if (btnEnabled.Text.Equals("Etkinlestir"))
		{
			btnEnabled.Text = "Devre disi";
			btnEnabled.ForeColor = Color.Red;
		}
		else
		{
			btnEnabled.Text = "Etkinlestir";
			btnEnabled.ForeColor = Color.Green;
		}
	}

	private void btnTown_Click_1(object sender, EventArgs e)
	{
		AddressHandler.SendPacket("4800");
	}

	private void Form1_FormClosed(object sender, FormClosedEventArgs e)
	{
		Application.Exit();
	}

	private void Form1_FormClosing(object sender, FormClosingEventArgs e)
	{
		Application.Exit();
	}

	private void cmbPotHp_SelectedIndexChanged(object sender, EventArgs e)
	{
		Functions.combotexthp = cmbPotHp.Text;
	}

	private void cmbPotMp_SelectedIndexChanged(object sender, EventArgs e)
	{
		Functions.combotextmp = cmbPotMp.Text;
	}

	private void checkBox1_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void chkGodMode_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void ProcessSkill(int skillID, int distance, int cooldown, int animation)
	{
		long num = SkillFunctions.GetSkillBase(skillID);
		AddressHandler.Write4Byte(num + 192, distance);
		AddressHandler.Write4Byte(num + 164, cooldown);
		AddressHandler.Write4Byte(num + 160, animation);
	}

	private void button1_Click(object sender, EventArgs e)
	{
		string value = CharFunctions.GetClass().ToString();
		int num = Convert.ToInt32(value);
		ProcessSkill(num * 1000 + 660, 29, 120, 13);
		ProcessSkill(num * 1000 + 545, 29, 120, 13);
		ProcessSkill(num * 1000 + 645, 29, 120, 13);
		ProcessSkill(num * 1000 + 542, 15, 0, 0);
		ProcessSkill(num * 1000 + 642, 15, 0, 0);
		ProcessSkill(num * 1000 + 551, 29, 33, 13);
		ProcessSkill(num * 1000 + 651, 29, 33, 13);
		ProcessSkill(num * 1000 + 518, 0, 0, 8);
		ProcessSkill(num * 1000 + 618, 0, 0, 8);
	}

	private void chkPk_CheckedChanged(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KOXP.Form1));
		this.txtWindowsName = new System.Windows.Forms.ComboBox();
		this.Menu = new System.Windows.Forms.TabControl();
		this.tabGeneral = new System.Windows.Forms.TabPage();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.lstBuffSc = new System.Windows.Forms.CheckedListBox();
		this.btnReset = new System.Windows.Forms.Button();
		this.groupBox10 = new System.Windows.Forms.GroupBox();
		this.chkLoot = new System.Windows.Forms.CheckBox();
		this.chkDc = new System.Windows.Forms.CheckBox();
		this.chkWh = new System.Windows.Forms.CheckBox();
		this.txtAttackTime = new System.Windows.Forms.Label();
		this.groupBox11 = new System.Windows.Forms.GroupBox();
		this.label13 = new System.Windows.Forms.Label();
		this.label12 = new System.Windows.Forms.Label();
		this.btnGo = new System.Windows.Forms.Button();
		this.txtY = new System.Windows.Forms.TextBox();
		this.txtX = new System.Windows.Forms.TextBox();
		this.txtSupplyCount = new System.Windows.Forms.Label();
		this.txtTotalTime = new System.Windows.Forms.Label();
		this.label16 = new System.Windows.Forms.Label();
		this.label17 = new System.Windows.Forms.Label();
		this.label15 = new System.Windows.Forms.Label();
		this.tabAttack = new System.Windows.Forms.TabPage();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.btnAddNearby = new System.Windows.Forms.Button();
		this.btnClear = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.lstSlot = new System.Windows.Forms.CheckedListBox();
		this.groupTimedSkills = new System.Windows.Forms.GroupBox();
		this.lstTimedSkills = new System.Windows.Forms.CheckedListBox();
		this.groupAttackSkills = new System.Windows.Forms.GroupBox();
		this.checkBox1 = new System.Windows.Forms.CheckBox();
		this.chkPk = new System.Windows.Forms.CheckBox();
		this.txtTarSelRange = new System.Windows.Forms.NumericUpDown();
		this.txtDelay = new System.Windows.Forms.NumericUpDown();
		this.txtAttackRange = new System.Windows.Forms.NumericUpDown();
		this.lblDelay = new System.Windows.Forms.Label();
		this.labelAttackRange = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.labelDistance = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.lstSkills = new System.Windows.Forms.CheckedListBox();
		this.chkRunToTarget = new System.Windows.Forms.CheckBox();
		this.chkAutoZ = new System.Windows.Forms.CheckBox();
		this.lblCenterX = new System.Windows.Forms.Label();
		this.chkBackToCenter = new System.Windows.Forms.CheckBox();
		this.lblCenterY = new System.Windows.Forms.Label();
		this.tabProtection = new System.Windows.Forms.TabPage();
		this.groupProtection = new System.Windows.Forms.GroupBox();
		this.groupSupply = new System.Windows.Forms.GroupBox();
		this.txtBook = new System.Windows.Forms.NumericUpDown();
		this.chkSupplyEnable = new System.Windows.Forms.CheckBox();
		this.chkBook = new System.Windows.Forms.CheckBox();
		this.txtSellSlot = new System.Windows.Forms.NumericUpDown();
		this.txtArrow = new System.Windows.Forms.NumericUpDown();
		this.txtWolf = new System.Windows.Forms.NumericUpDown();
		this.label18 = new System.Windows.Forms.Label();
		this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
		this.label5 = new System.Windows.Forms.Label();
		this.txtGodModeMp = new System.Windows.Forms.NumericUpDown();
		this.cmbPotMp = new System.Windows.Forms.ComboBox();
		this.cmbPotHp = new System.Windows.Forms.ComboBox();
		this.txtMinorHeal = new System.Windows.Forms.NumericUpDown();
		this.txtGodModeHp = new System.Windows.Forms.NumericUpDown();
		this.txtEscape = new System.Windows.Forms.NumericUpDown();
		this.txtPotMp = new System.Windows.Forms.NumericUpDown();
		this.txtPotHp = new System.Windows.Forms.NumericUpDown();
		this.label3 = new System.Windows.Forms.Label();
		this.lblPerMinorHeal = new System.Windows.Forms.Label();
		this.labelHp = new System.Windows.Forms.Label();
		this.chkPotHp = new System.Windows.Forms.CheckBox();
		this.label2 = new System.Windows.Forms.Label();
		this.chkMinorHeal = new System.Windows.Forms.CheckBox();
		this.chkPotMp = new System.Windows.Forms.CheckBox();
		this.label1 = new System.Windows.Forms.Label();
		this.chkGodMode = new System.Windows.Forms.CheckBox();
		this.chkEscape = new System.Windows.Forms.CheckBox();
		this.tabParty = new System.Windows.Forms.TabPage();
		this.groupBox7 = new System.Windows.Forms.GroupBox();
		this.chkPartyControl = new System.Windows.Forms.CheckBox();
		this.chkAutoParty = new System.Windows.Forms.CheckBox();
		this.groupBox5 = new System.Windows.Forms.GroupBox();
		this.lstPartyPlayers = new System.Windows.Forms.ListBox();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.chkPartySend = new System.Windows.Forms.CheckBox();
		this.btnDeletePlayer = new System.Windows.Forms.Button();
		this.btnClearPlayerList = new System.Windows.Forms.Button();
		this.btnAddNearbyPlayers = new System.Windows.Forms.Button();
		this.btnAddPlayerNick = new System.Windows.Forms.Button();
		this.txtNick = new System.Windows.Forms.TextBox();
		this.label7 = new System.Windows.Forms.Label();
		this.lstPlayers = new System.Windows.Forms.CheckedListBox();
		this.groupBox6 = new System.Windows.Forms.GroupBox();
		this.lstPartyInfo = new System.Windows.Forms.ListBox();
		this.chkSellAllItems = new System.Windows.Forms.CheckBox();
		this.chkRpr = new System.Windows.Forms.CheckBox();
		this.chkArrow = new System.Windows.Forms.CheckBox();
		this.chkWolf = new System.Windows.Forms.CheckBox();
		this.label9 = new System.Windows.Forms.Label();
		this.tabPriestHeal = new System.Windows.Forms.TabPage();
		this.groupHeal = new System.Windows.Forms.GroupBox();
		this.partydestekchk = new System.Windows.Forms.CheckBox();
		this.label11 = new System.Windows.Forms.Label();
		this.txtHeal = new System.Windows.Forms.NumericUpDown();
		this.label4 = new System.Windows.Forms.Label();
		this.lstHealSkills = new System.Windows.Forms.CheckedListBox();
		this.tabPage2 = new System.Windows.Forms.TabPage();
		this.button1 = new System.Windows.Forms.Button();
		this.tabPage1 = new System.Windows.Forms.TabPage();
		this.btnMs = new System.Windows.Forms.Button();
		this.tabMagicAnvil = new System.Windows.Forms.TabPage();
		this.groupBox8 = new System.Windows.Forms.GroupBox();
		this.lblUpgStatus = new System.Windows.Forms.Label();
		this.txtUpgMaxDelay = new System.Windows.Forms.NumericUpDown();
		this.txtUpgMinDelay = new System.Windows.Forms.NumericUpDown();
		this.lblBetween = new System.Windows.Forms.Label();
		this.chkRandom = new System.Windows.Forms.CheckBox();
		this.lblUpgDelay = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.btnUpgrade = new System.Windows.Forms.Button();
		this.cmbUpgradeSc = new System.Windows.Forms.ComboBox();
		this.btnInject = new System.Windows.Forms.Button();
		this.txtStatus = new System.Windows.Forms.Label();
		this.txtPerHp = new System.Windows.Forms.Label();
		this.txtPerMp = new System.Windows.Forms.Label();
		this.txtPerExp = new System.Windows.Forms.Label();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.barExp = new KOXP.UI.ProgressBarEx();
		this.barMp = new KOXP.UI.ProgressBarEx();
		this.barHp = new KOXP.UI.ProgressBarEx();
		this.chkAlwaysOnTop = new System.Windows.Forms.CheckBox();
		this.timerPotion = new System.Windows.Forms.Timer(this.components);
		this.timerSupplyControl = new System.Windows.Forms.Timer(this.components);
		this.timerBackToCenter = new System.Windows.Forms.Timer(this.components);
		this.timerAttackR = new System.Windows.Forms.Timer(this.components);
		this.timerParty = new System.Windows.Forms.Timer(this.components);
		this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
		this.btnHide = new System.Windows.Forms.Button();
		this.btnSellItems = new System.Windows.Forms.Button();
		this.chkDebug = new System.Windows.Forms.CheckBox();
		this.btnEnabled = new System.Windows.Forms.Button();
		this.btnStartAttack = new System.Windows.Forms.Button();
		this.btnTown = new System.Windows.Forms.Button();
		this.Menu.SuspendLayout();
		this.tabGeneral.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox10.SuspendLayout();
		this.groupBox11.SuspendLayout();
		this.tabAttack.SuspendLayout();
		this.groupBox1.SuspendLayout();
		this.groupTimedSkills.SuspendLayout();
		this.groupAttackSkills.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtTarSelRange).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtDelay).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtAttackRange).BeginInit();
		this.tabProtection.SuspendLayout();
		this.groupProtection.SuspendLayout();
		this.groupSupply.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtBook).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtSellSlot).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtArrow).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtWolf).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtGodModeMp).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtMinorHeal).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtGodModeHp).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtEscape).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtPotMp).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtPotHp).BeginInit();
		this.tabParty.SuspendLayout();
		this.groupBox7.SuspendLayout();
		this.groupBox5.SuspendLayout();
		this.groupBox4.SuspendLayout();
		this.groupBox6.SuspendLayout();
		this.tabPriestHeal.SuspendLayout();
		this.groupHeal.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtHeal).BeginInit();
		this.tabPage2.SuspendLayout();
		this.tabPage1.SuspendLayout();
		this.tabMagicAnvil.SuspendLayout();
		this.groupBox8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtUpgMaxDelay).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtUpgMinDelay).BeginInit();
		this.groupBox3.SuspendLayout();
		base.SuspendLayout();
		this.txtWindowsName.FormattingEnabled = true;
		resources.ApplyResources(this.txtWindowsName, "txtWindowsName");
		this.txtWindowsName.Name = "txtWindowsName";
		this.txtWindowsName.DropDown += new System.EventHandler(txtWindowsName_DropDown);
		this.Menu.Controls.Add(this.tabGeneral);
		this.Menu.Controls.Add(this.tabAttack);
		this.Menu.Controls.Add(this.tabProtection);
		this.Menu.Controls.Add(this.tabParty);
		resources.ApplyResources(this.Menu, "Menu");
		this.Menu.Name = "Menu";
		this.Menu.SelectedIndex = 0;
		this.tabGeneral.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		resources.ApplyResources(this.tabGeneral, "tabGeneral");
		this.tabGeneral.Controls.Add(this.groupBox2);
		this.tabGeneral.Controls.Add(this.btnReset);
		this.tabGeneral.Controls.Add(this.groupBox10);
		this.tabGeneral.Controls.Add(this.txtAttackTime);
		this.tabGeneral.Controls.Add(this.groupBox11);
		this.tabGeneral.Controls.Add(this.txtSupplyCount);
		this.tabGeneral.Controls.Add(this.txtTotalTime);
		this.tabGeneral.Controls.Add(this.label16);
		this.tabGeneral.Controls.Add(this.label17);
		this.tabGeneral.Controls.Add(this.label15);
		this.tabGeneral.ForeColor = System.Drawing.SystemColors.ControlText;
		this.tabGeneral.Name = "tabGeneral";
		this.groupBox2.Controls.Add(this.lstBuffSc);
		resources.ApplyResources(this.groupBox2, "groupBox2");
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.TabStop = false;
		this.lstBuffSc.CheckOnClick = true;
		this.lstBuffSc.FormattingEnabled = true;
		resources.ApplyResources(this.lstBuffSc, "lstBuffSc");
		this.lstBuffSc.MultiColumn = true;
		this.lstBuffSc.Name = "lstBuffSc";
		resources.ApplyResources(this.btnReset, "btnReset");
		this.btnReset.Name = "btnReset";
		this.btnReset.UseVisualStyleBackColor = true;
		this.btnReset.Click += new System.EventHandler(btnReset_Click);
		this.groupBox10.Controls.Add(this.chkLoot);
		this.groupBox10.Controls.Add(this.chkDc);
		this.groupBox10.Controls.Add(this.chkWh);
		resources.ApplyResources(this.groupBox10, "groupBox10");
		this.groupBox10.Name = "groupBox10";
		this.groupBox10.TabStop = false;
		resources.ApplyResources(this.chkLoot, "chkLoot");
		this.chkLoot.BackColor = System.Drawing.Color.Transparent;
		this.chkLoot.ForeColor = System.Drawing.Color.Black;
		this.chkLoot.Name = "chkLoot";
		this.chkLoot.UseVisualStyleBackColor = false;
		this.chkLoot.CheckedChanged += new System.EventHandler(chkLoot_CheckedChanged);
		resources.ApplyResources(this.chkDc, "chkDc");
		this.chkDc.BackColor = System.Drawing.Color.Transparent;
		this.chkDc.ForeColor = System.Drawing.Color.Black;
		this.chkDc.Name = "chkDc";
		this.chkDc.UseVisualStyleBackColor = false;
		resources.ApplyResources(this.chkWh, "chkWh");
		this.chkWh.BackColor = System.Drawing.Color.Transparent;
		this.chkWh.ForeColor = System.Drawing.Color.Black;
		this.chkWh.Name = "chkWh";
		this.chkWh.UseVisualStyleBackColor = false;
		this.chkWh.CheckedChanged += new System.EventHandler(chkWh_CheckedChanged);
		resources.ApplyResources(this.txtAttackTime, "txtAttackTime");
		this.txtAttackTime.Name = "txtAttackTime";
		this.txtAttackTime.Click += new System.EventHandler(txtAttackTime_Click);
		this.groupBox11.Controls.Add(this.label13);
		this.groupBox11.Controls.Add(this.label12);
		this.groupBox11.Controls.Add(this.btnGo);
		this.groupBox11.Controls.Add(this.txtY);
		this.groupBox11.Controls.Add(this.txtX);
		resources.ApplyResources(this.groupBox11, "groupBox11");
		this.groupBox11.Name = "groupBox11";
		this.groupBox11.TabStop = false;
		resources.ApplyResources(this.label13, "label13");
		this.label13.Name = "label13";
		resources.ApplyResources(this.label12, "label12");
		this.label12.Name = "label12";
		resources.ApplyResources(this.btnGo, "btnGo");
		this.btnGo.Name = "btnGo";
		this.btnGo.UseVisualStyleBackColor = true;
		this.btnGo.Click += new System.EventHandler(btnGo_Click);
		resources.ApplyResources(this.txtY, "txtY");
		this.txtY.Name = "txtY";
		resources.ApplyResources(this.txtX, "txtX");
		this.txtX.Name = "txtX";
		resources.ApplyResources(this.txtSupplyCount, "txtSupplyCount");
		this.txtSupplyCount.Name = "txtSupplyCount";
		resources.ApplyResources(this.txtTotalTime, "txtTotalTime");
		this.txtTotalTime.Name = "txtTotalTime";
		resources.ApplyResources(this.label16, "label16");
		this.label16.Name = "label16";
		resources.ApplyResources(this.label17, "label17");
		this.label17.Name = "label17";
		resources.ApplyResources(this.label15, "label15");
		this.label15.Name = "label15";
		this.tabAttack.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.tabAttack.Controls.Add(this.groupBox1);
		this.tabAttack.Controls.Add(this.groupTimedSkills);
		this.tabAttack.Controls.Add(this.groupAttackSkills);
		resources.ApplyResources(this.tabAttack, "tabAttack");
		this.tabAttack.Name = "tabAttack";
		this.groupBox1.Controls.Add(this.btnAddNearby);
		this.groupBox1.Controls.Add(this.btnClear);
		this.groupBox1.Controls.Add(this.btnDelete);
		this.groupBox1.Controls.Add(this.btnAdd);
		this.groupBox1.Controls.Add(this.lstSlot);
		resources.ApplyResources(this.groupBox1, "groupBox1");
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.TabStop = false;
		resources.ApplyResources(this.btnAddNearby, "btnAddNearby");
		this.btnAddNearby.Name = "btnAddNearby";
		this.btnAddNearby.UseVisualStyleBackColor = true;
		this.btnAddNearby.Click += new System.EventHandler(btnAddNearby_Click);
		resources.ApplyResources(this.btnClear, "btnClear");
		this.btnClear.Name = "btnClear";
		this.btnClear.UseVisualStyleBackColor = true;
		this.btnClear.Click += new System.EventHandler(btnClear_Click);
		resources.ApplyResources(this.btnDelete, "btnDelete");
		this.btnDelete.Name = "btnDelete";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnDelete.Click += new System.EventHandler(btnDelete_Click);
		resources.ApplyResources(this.btnAdd, "btnAdd");
		this.btnAdd.Name = "btnAdd";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.btnAdd.Click += new System.EventHandler(btnAdd_Click);
		this.lstSlot.CheckOnClick = true;
		this.lstSlot.FormattingEnabled = true;
		resources.ApplyResources(this.lstSlot, "lstSlot");
		this.lstSlot.Name = "lstSlot";
		this.groupTimedSkills.Controls.Add(this.lstTimedSkills);
		resources.ApplyResources(this.groupTimedSkills, "groupTimedSkills");
		this.groupTimedSkills.Name = "groupTimedSkills";
		this.groupTimedSkills.TabStop = false;
		this.lstTimedSkills.FormattingEnabled = true;
		resources.ApplyResources(this.lstTimedSkills, "lstTimedSkills");
		this.lstTimedSkills.Name = "lstTimedSkills";
		this.groupAttackSkills.Controls.Add(this.checkBox1);
		this.groupAttackSkills.Controls.Add(this.chkPk);
		this.groupAttackSkills.Controls.Add(this.txtTarSelRange);
		this.groupAttackSkills.Controls.Add(this.txtDelay);
		this.groupAttackSkills.Controls.Add(this.txtAttackRange);
		this.groupAttackSkills.Controls.Add(this.lblDelay);
		this.groupAttackSkills.Controls.Add(this.labelAttackRange);
		this.groupAttackSkills.Controls.Add(this.label14);
		this.groupAttackSkills.Controls.Add(this.labelDistance);
		this.groupAttackSkills.Controls.Add(this.label6);
		this.groupAttackSkills.Controls.Add(this.lstSkills);
		this.groupAttackSkills.Controls.Add(this.chkRunToTarget);
		this.groupAttackSkills.Controls.Add(this.chkAutoZ);
		this.groupAttackSkills.Controls.Add(this.lblCenterX);
		this.groupAttackSkills.Controls.Add(this.chkBackToCenter);
		this.groupAttackSkills.Controls.Add(this.lblCenterY);
		resources.ApplyResources(this.groupAttackSkills, "groupAttackSkills");
		this.groupAttackSkills.Name = "groupAttackSkills";
		this.groupAttackSkills.TabStop = false;
		resources.ApplyResources(this.checkBox1, "checkBox1");
		this.checkBox1.Name = "checkBox1";
		this.checkBox1.UseVisualStyleBackColor = true;
		this.checkBox1.CheckedChanged += new System.EventHandler(checkBox1_CheckedChanged);
		resources.ApplyResources(this.chkPk, "chkPk");
		this.chkPk.Name = "chkPk";
		this.chkPk.UseVisualStyleBackColor = true;
		this.chkPk.CheckedChanged += new System.EventHandler(chkPk_CheckedChanged);
		resources.ApplyResources(this.txtTarSelRange, "txtTarSelRange");
		this.txtTarSelRange.Maximum = new decimal(new int[4] { 300, 0, 0, 0 });
		this.txtTarSelRange.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.txtTarSelRange.Name = "txtTarSelRange";
		this.txtTarSelRange.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this.txtTarSelRange.ValueChanged += new System.EventHandler(txtTarSelRange_ValueChanged);
		resources.ApplyResources(this.txtDelay, "txtDelay");
		this.txtDelay.Increment = new decimal(new int[4] { 50, 0, 0, 0 });
		this.txtDelay.Maximum = new decimal(new int[4] { 5000, 0, 0, 0 });
		this.txtDelay.Minimum = new decimal(new int[4] { 100, 0, 0, 0 });
		this.txtDelay.Name = "txtDelay";
		this.txtDelay.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		this.txtDelay.ValueChanged += new System.EventHandler(txtDelay_ValueChanged);
		resources.ApplyResources(this.txtAttackRange, "txtAttackRange");
		this.txtAttackRange.Maximum = new decimal(new int[4] { 150, 0, 0, 0 });
		this.txtAttackRange.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.txtAttackRange.Name = "txtAttackRange";
		this.txtAttackRange.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this.txtAttackRange.ValueChanged += new System.EventHandler(txtAttackRange_ValueChanged);
		resources.ApplyResources(this.lblDelay, "lblDelay");
		this.lblDelay.Name = "lblDelay";
		resources.ApplyResources(this.labelAttackRange, "labelAttackRange");
		this.labelAttackRange.Name = "labelAttackRange";
		resources.ApplyResources(this.label14, "label14");
		this.label14.Name = "label14";
		resources.ApplyResources(this.labelDistance, "labelDistance");
		this.labelDistance.Name = "labelDistance";
		resources.ApplyResources(this.label6, "label6");
		this.label6.Name = "label6";
		this.lstSkills.CheckOnClick = true;
		this.lstSkills.FormattingEnabled = true;
		resources.ApplyResources(this.lstSkills, "lstSkills");
		this.lstSkills.Name = "lstSkills";
		this.lstSkills.SelectedIndexChanged += new System.EventHandler(lstSkills_SelectedIndexChanged);
		resources.ApplyResources(this.chkRunToTarget, "chkRunToTarget");
		this.chkRunToTarget.Checked = true;
		this.chkRunToTarget.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkRunToTarget.Name = "chkRunToTarget";
		this.chkRunToTarget.UseVisualStyleBackColor = true;
		this.chkRunToTarget.CheckedChanged += new System.EventHandler(chkRunToTarget_CheckedChanged);
		this.chkRunToTarget.CheckStateChanged += new System.EventHandler(chkRunToTarget_CheckStateChanged);
		resources.ApplyResources(this.chkAutoZ, "chkAutoZ");
		this.chkAutoZ.Checked = true;
		this.chkAutoZ.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkAutoZ.Name = "chkAutoZ";
		this.chkAutoZ.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.lblCenterX, "lblCenterX");
		this.lblCenterX.Name = "lblCenterX";
		resources.ApplyResources(this.chkBackToCenter, "chkBackToCenter");
		this.chkBackToCenter.Name = "chkBackToCenter";
		this.chkBackToCenter.UseVisualStyleBackColor = true;
		this.chkBackToCenter.CheckedChanged += new System.EventHandler(chkBackToCenter_CheckedChanged);
		resources.ApplyResources(this.lblCenterY, "lblCenterY");
		this.lblCenterY.Name = "lblCenterY";
		this.tabProtection.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.tabProtection.Controls.Add(this.groupProtection);
		resources.ApplyResources(this.tabProtection, "tabProtection");
		this.tabProtection.Name = "tabProtection";
		this.groupProtection.Controls.Add(this.groupSupply);
		this.groupProtection.Controls.Add(this.label18);
		this.groupProtection.Controls.Add(this.numericUpDown1);
		this.groupProtection.Controls.Add(this.label5);
		this.groupProtection.Controls.Add(this.txtGodModeMp);
		this.groupProtection.Controls.Add(this.cmbPotMp);
		this.groupProtection.Controls.Add(this.cmbPotHp);
		this.groupProtection.Controls.Add(this.txtMinorHeal);
		this.groupProtection.Controls.Add(this.txtGodModeHp);
		this.groupProtection.Controls.Add(this.txtEscape);
		this.groupProtection.Controls.Add(this.txtPotMp);
		this.groupProtection.Controls.Add(this.txtPotHp);
		this.groupProtection.Controls.Add(this.label3);
		this.groupProtection.Controls.Add(this.lblPerMinorHeal);
		this.groupProtection.Controls.Add(this.labelHp);
		this.groupProtection.Controls.Add(this.chkPotHp);
		this.groupProtection.Controls.Add(this.label2);
		this.groupProtection.Controls.Add(this.chkMinorHeal);
		this.groupProtection.Controls.Add(this.chkPotMp);
		this.groupProtection.Controls.Add(this.label1);
		this.groupProtection.Controls.Add(this.chkGodMode);
		this.groupProtection.Controls.Add(this.chkEscape);
		resources.ApplyResources(this.groupProtection, "groupProtection");
		this.groupProtection.Name = "groupProtection";
		this.groupProtection.TabStop = false;
		this.groupSupply.Controls.Add(this.txtBook);
		this.groupSupply.Controls.Add(this.chkSupplyEnable);
		this.groupSupply.Controls.Add(this.chkBook);
		this.groupSupply.Controls.Add(this.txtSellSlot);
		this.groupSupply.Controls.Add(this.txtArrow);
		this.groupSupply.Controls.Add(this.txtWolf);
		resources.ApplyResources(this.groupSupply, "groupSupply");
		this.groupSupply.Name = "groupSupply";
		this.groupSupply.TabStop = false;
		resources.ApplyResources(this.txtBook, "txtBook");
		this.txtBook.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
		this.txtBook.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.txtBook.Name = "txtBook";
		this.txtBook.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		resources.ApplyResources(this.chkSupplyEnable, "chkSupplyEnable");
		this.chkSupplyEnable.Name = "chkSupplyEnable";
		this.chkSupplyEnable.UseVisualStyleBackColor = true;
		this.chkSupplyEnable.CheckedChanged += new System.EventHandler(chkSupplyEnable_CheckedChanged);
		resources.ApplyResources(this.chkBook, "chkBook");
		this.chkBook.Name = "chkBook";
		this.chkBook.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.txtSellSlot, "txtSellSlot");
		this.txtSellSlot.Maximum = new decimal(new int[4] { 27, 0, 0, 0 });
		this.txtSellSlot.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.txtSellSlot.Name = "txtSellSlot";
		this.txtSellSlot.Value = new decimal(new int[4] { 27, 0, 0, 0 });
		resources.ApplyResources(this.txtArrow, "txtArrow");
		this.txtArrow.Maximum = new decimal(new int[4] { 9998, 0, 0, 0 });
		this.txtArrow.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.txtArrow.Name = "txtArrow";
		this.txtArrow.Value = new decimal(new int[4] { 9998, 0, 0, 0 });
		resources.ApplyResources(this.txtWolf, "txtWolf");
		this.txtWolf.Maximum = new decimal(new int[4] { 500, 0, 0, 0 });
		this.txtWolf.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.txtWolf.Name = "txtWolf";
		this.txtWolf.Value = new decimal(new int[4] { 30, 0, 0, 0 });
		resources.ApplyResources(this.label18, "label18");
		this.label18.Name = "label18";
		resources.ApplyResources(this.numericUpDown1, "numericUpDown1");
		this.numericUpDown1.Name = "numericUpDown1";
		this.numericUpDown1.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		this.numericUpDown1.ValueChanged += new System.EventHandler(numericUpDown1_ValueChanged);
		resources.ApplyResources(this.label5, "label5");
		this.label5.Name = "label5";
		resources.ApplyResources(this.txtGodModeMp, "txtGodModeMp");
		this.txtGodModeMp.Name = "txtGodModeMp";
		this.txtGodModeMp.Value = new decimal(new int[4] { 35, 0, 0, 0 });
		this.cmbPotMp.FormattingEnabled = true;
		resources.ApplyResources(this.cmbPotMp, "cmbPotMp");
		this.cmbPotMp.Name = "cmbPotMp";
		this.cmbPotMp.DropDown += new System.EventHandler(cmbPotMp_DropDown);
		this.cmbPotMp.SelectedIndexChanged += new System.EventHandler(cmbPotMp_SelectedIndexChanged);
		this.cmbPotHp.FormattingEnabled = true;
		resources.ApplyResources(this.cmbPotHp, "cmbPotHp");
		this.cmbPotHp.Name = "cmbPotHp";
		this.cmbPotHp.DropDown += new System.EventHandler(cmbPotHp_DropDown);
		this.cmbPotHp.SelectedIndexChanged += new System.EventHandler(cmbPotHp_SelectedIndexChanged);
		resources.ApplyResources(this.txtMinorHeal, "txtMinorHeal");
		this.txtMinorHeal.Name = "txtMinorHeal";
		this.txtMinorHeal.Value = new decimal(new int[4] { 80, 0, 0, 0 });
		resources.ApplyResources(this.txtGodModeHp, "txtGodModeHp");
		this.txtGodModeHp.Name = "txtGodModeHp";
		this.txtGodModeHp.Value = new decimal(new int[4] { 85, 0, 0, 0 });
		resources.ApplyResources(this.txtEscape, "txtEscape");
		this.txtEscape.Name = "txtEscape";
		this.txtEscape.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		resources.ApplyResources(this.txtPotMp, "txtPotMp");
		this.txtPotMp.Name = "txtPotMp";
		this.txtPotMp.Value = new decimal(new int[4] { 25, 0, 0, 0 });
		resources.ApplyResources(this.txtPotHp, "txtPotHp");
		this.txtPotHp.Name = "txtPotHp";
		this.txtPotHp.Value = new decimal(new int[4] { 75, 0, 0, 0 });
		resources.ApplyResources(this.label3, "label3");
		this.label3.Name = "label3";
		resources.ApplyResources(this.lblPerMinorHeal, "lblPerMinorHeal");
		this.lblPerMinorHeal.Name = "lblPerMinorHeal";
		resources.ApplyResources(this.labelHp, "labelHp");
		this.labelHp.Name = "labelHp";
		resources.ApplyResources(this.chkPotHp, "chkPotHp");
		this.chkPotHp.Name = "chkPotHp";
		this.chkPotHp.UseVisualStyleBackColor = true;
		this.chkPotHp.CheckedChanged += new System.EventHandler(chkPotHp_CheckedChanged);
		resources.ApplyResources(this.label2, "label2");
		this.label2.Name = "label2";
		resources.ApplyResources(this.chkMinorHeal, "chkMinorHeal");
		this.chkMinorHeal.Name = "chkMinorHeal";
		this.chkMinorHeal.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.chkPotMp, "chkPotMp");
		this.chkPotMp.Name = "chkPotMp";
		this.chkPotMp.UseVisualStyleBackColor = true;
		this.chkPotMp.CheckedChanged += new System.EventHandler(chkPotMp_CheckedChanged);
		resources.ApplyResources(this.label1, "label1");
		this.label1.Name = "label1";
		resources.ApplyResources(this.chkGodMode, "chkGodMode");
		this.chkGodMode.Name = "chkGodMode";
		this.chkGodMode.UseVisualStyleBackColor = true;
		this.chkGodMode.CheckedChanged += new System.EventHandler(chkGodMode_CheckedChanged);
		resources.ApplyResources(this.chkEscape, "chkEscape");
		this.chkEscape.Name = "chkEscape";
		this.chkEscape.UseVisualStyleBackColor = true;
		this.tabParty.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.tabParty.Controls.Add(this.groupBox7);
		this.tabParty.Controls.Add(this.groupBox5);
		this.tabParty.Controls.Add(this.groupBox4);
		this.tabParty.Controls.Add(this.groupBox6);
		resources.ApplyResources(this.tabParty, "tabParty");
		this.tabParty.Name = "tabParty";
		this.groupBox7.Controls.Add(this.chkPartyControl);
		this.groupBox7.Controls.Add(this.chkAutoParty);
		resources.ApplyResources(this.groupBox7, "groupBox7");
		this.groupBox7.Name = "groupBox7";
		this.groupBox7.TabStop = false;
		resources.ApplyResources(this.chkPartyControl, "chkPartyControl");
		this.chkPartyControl.Name = "chkPartyControl";
		this.chkPartyControl.UseVisualStyleBackColor = true;
		this.chkPartyControl.CheckedChanged += new System.EventHandler(chkPartyControl_CheckedChanged);
		resources.ApplyResources(this.chkAutoParty, "chkAutoParty");
		this.chkAutoParty.Name = "chkAutoParty";
		this.chkAutoParty.UseVisualStyleBackColor = true;
		this.chkAutoParty.CheckedChanged += new System.EventHandler(chkAutoParty_CheckedChanged);
		this.groupBox5.Controls.Add(this.lstPartyPlayers);
		resources.ApplyResources(this.groupBox5, "groupBox5");
		this.groupBox5.Name = "groupBox5";
		this.groupBox5.TabStop = false;
		this.lstPartyPlayers.FormattingEnabled = true;
		resources.ApplyResources(this.lstPartyPlayers, "lstPartyPlayers");
		this.lstPartyPlayers.Name = "lstPartyPlayers";
		this.groupBox4.Controls.Add(this.chkPartySend);
		this.groupBox4.Controls.Add(this.btnDeletePlayer);
		this.groupBox4.Controls.Add(this.btnClearPlayerList);
		this.groupBox4.Controls.Add(this.btnAddNearbyPlayers);
		this.groupBox4.Controls.Add(this.btnAddPlayerNick);
		this.groupBox4.Controls.Add(this.txtNick);
		this.groupBox4.Controls.Add(this.label7);
		this.groupBox4.Controls.Add(this.lstPlayers);
		resources.ApplyResources(this.groupBox4, "groupBox4");
		this.groupBox4.Name = "groupBox4";
		this.groupBox4.TabStop = false;
		resources.ApplyResources(this.chkPartySend, "chkPartySend");
		this.chkPartySend.Name = "chkPartySend";
		this.chkPartySend.UseVisualStyleBackColor = true;
		this.chkPartySend.CheckedChanged += new System.EventHandler(chkPartySend_CheckedChanged);
		resources.ApplyResources(this.btnDeletePlayer, "btnDeletePlayer");
		this.btnDeletePlayer.Name = "btnDeletePlayer";
		this.btnDeletePlayer.UseVisualStyleBackColor = true;
		this.btnDeletePlayer.Click += new System.EventHandler(btnDeletePlayer_Click);
		resources.ApplyResources(this.btnClearPlayerList, "btnClearPlayerList");
		this.btnClearPlayerList.Name = "btnClearPlayerList";
		this.btnClearPlayerList.UseVisualStyleBackColor = true;
		this.btnClearPlayerList.Click += new System.EventHandler(btnClearPlayerList_Click);
		resources.ApplyResources(this.btnAddNearbyPlayers, "btnAddNearbyPlayers");
		this.btnAddNearbyPlayers.Name = "btnAddNearbyPlayers";
		this.btnAddNearbyPlayers.UseVisualStyleBackColor = true;
		this.btnAddNearbyPlayers.Click += new System.EventHandler(btnAddNearbyPlayers_Click);
		resources.ApplyResources(this.btnAddPlayerNick, "btnAddPlayerNick");
		this.btnAddPlayerNick.Name = "btnAddPlayerNick";
		this.btnAddPlayerNick.UseVisualStyleBackColor = true;
		this.btnAddPlayerNick.Click += new System.EventHandler(btnAddPlayerNick_Click);
		resources.ApplyResources(this.txtNick, "txtNick");
		this.txtNick.Name = "txtNick";
		resources.ApplyResources(this.label7, "label7");
		this.label7.Name = "label7";
		this.lstPlayers.CheckOnClick = true;
		this.lstPlayers.FormattingEnabled = true;
		resources.ApplyResources(this.lstPlayers, "lstPlayers");
		this.lstPlayers.Name = "lstPlayers";
		this.groupBox6.Controls.Add(this.lstPartyInfo);
		resources.ApplyResources(this.groupBox6, "groupBox6");
		this.groupBox6.Name = "groupBox6";
		this.groupBox6.TabStop = false;
		this.lstPartyInfo.FormattingEnabled = true;
		resources.ApplyResources(this.lstPartyInfo, "lstPartyInfo");
		this.lstPartyInfo.Name = "lstPartyInfo";
		resources.ApplyResources(this.chkSellAllItems, "chkSellAllItems");
		this.chkSellAllItems.Name = "chkSellAllItems";
		this.chkSellAllItems.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.chkRpr, "chkRpr");
		this.chkRpr.Name = "chkRpr";
		this.chkRpr.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.chkArrow, "chkArrow");
		this.chkArrow.Name = "chkArrow";
		this.chkArrow.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.chkWolf, "chkWolf");
		this.chkWolf.Name = "chkWolf";
		this.chkWolf.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.label9, "label9");
		this.label9.ForeColor = System.Drawing.Color.Black;
		this.label9.Name = "label9";
		this.tabPriestHeal.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.tabPriestHeal.Controls.Add(this.groupHeal);
		resources.ApplyResources(this.tabPriestHeal, "tabPriestHeal");
		this.tabPriestHeal.Name = "tabPriestHeal";
		this.groupHeal.Controls.Add(this.partydestekchk);
		this.groupHeal.Controls.Add(this.label11);
		this.groupHeal.Controls.Add(this.txtHeal);
		this.groupHeal.Controls.Add(this.label4);
		this.groupHeal.Controls.Add(this.lstHealSkills);
		resources.ApplyResources(this.groupHeal, "groupHeal");
		this.groupHeal.Name = "groupHeal";
		this.groupHeal.TabStop = false;
		resources.ApplyResources(this.partydestekchk, "partydestekchk");
		this.partydestekchk.Name = "partydestekchk";
		this.partydestekchk.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.label11, "label11");
		this.label11.Name = "label11";
		resources.ApplyResources(this.txtHeal, "txtHeal");
		this.txtHeal.Name = "txtHeal";
		this.txtHeal.Value = new decimal(new int[4] { 75, 0, 0, 0 });
		resources.ApplyResources(this.label4, "label4");
		this.label4.Name = "label4";
		this.lstHealSkills.CheckOnClick = true;
		this.lstHealSkills.FormattingEnabled = true;
		resources.ApplyResources(this.lstHealSkills, "lstHealSkills");
		this.lstHealSkills.Name = "lstHealSkills";
		this.tabPage2.Controls.Add(this.button1);
		resources.ApplyResources(this.tabPage2, "tabPage2");
		this.tabPage2.Name = "tabPage2";
		this.tabPage2.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.button1, "button1");
		this.button1.Name = "button1";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(button1_Click);
		this.tabPage1.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.tabPage1.Controls.Add(this.btnMs);
		resources.ApplyResources(this.tabPage1, "tabPage1");
		this.tabPage1.Name = "tabPage1";
		this.btnMs.BackColor = System.Drawing.Color.Transparent;
		resources.ApplyResources(this.btnMs, "btnMs");
		this.btnMs.Name = "btnMs";
		this.btnMs.UseVisualStyleBackColor = false;
		this.tabMagicAnvil.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.tabMagicAnvil.Controls.Add(this.groupBox8);
		resources.ApplyResources(this.tabMagicAnvil, "tabMagicAnvil");
		this.tabMagicAnvil.Name = "tabMagicAnvil";
		this.groupBox8.Controls.Add(this.lblUpgStatus);
		this.groupBox8.Controls.Add(this.txtUpgMaxDelay);
		this.groupBox8.Controls.Add(this.txtUpgMinDelay);
		this.groupBox8.Controls.Add(this.lblBetween);
		this.groupBox8.Controls.Add(this.chkRandom);
		this.groupBox8.Controls.Add(this.lblUpgDelay);
		this.groupBox8.Controls.Add(this.label8);
		this.groupBox8.Controls.Add(this.btnUpgrade);
		this.groupBox8.Controls.Add(this.cmbUpgradeSc);
		resources.ApplyResources(this.groupBox8, "groupBox8");
		this.groupBox8.Name = "groupBox8";
		this.groupBox8.TabStop = false;
		resources.ApplyResources(this.lblUpgStatus, "lblUpgStatus");
		this.lblUpgStatus.Name = "lblUpgStatus";
		resources.ApplyResources(this.txtUpgMaxDelay, "txtUpgMaxDelay");
		this.txtUpgMaxDelay.Maximum = new decimal(new int[4] { 30000, 0, 0, 0 });
		this.txtUpgMaxDelay.Name = "txtUpgMaxDelay";
		this.txtUpgMaxDelay.Value = new decimal(new int[4] { 500, 0, 0, 0 });
		resources.ApplyResources(this.txtUpgMinDelay, "txtUpgMinDelay");
		this.txtUpgMinDelay.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		this.txtUpgMinDelay.Name = "txtUpgMinDelay";
		this.txtUpgMinDelay.Value = new decimal(new int[4] { 150, 0, 0, 0 });
		resources.ApplyResources(this.lblBetween, "lblBetween");
		this.lblBetween.Name = "lblBetween";
		resources.ApplyResources(this.chkRandom, "chkRandom");
		this.chkRandom.Name = "chkRandom";
		this.chkRandom.UseVisualStyleBackColor = true;
		this.chkRandom.CheckedChanged += new System.EventHandler(chkRandom_CheckedChanged);
		resources.ApplyResources(this.lblUpgDelay, "lblUpgDelay");
		this.lblUpgDelay.Name = "lblUpgDelay";
		resources.ApplyResources(this.label8, "label8");
		this.label8.Name = "label8";
		resources.ApplyResources(this.btnUpgrade, "btnUpgrade");
		this.btnUpgrade.Name = "btnUpgrade";
		this.btnUpgrade.UseVisualStyleBackColor = true;
		this.btnUpgrade.Click += new System.EventHandler(btnUpgrade_Click);
		resources.ApplyResources(this.cmbUpgradeSc, "cmbUpgradeSc");
		this.cmbUpgradeSc.Name = "cmbUpgradeSc";
		this.cmbUpgradeSc.DropDown += new System.EventHandler(cmbUpgradeSc_DropDown);
		this.btnInject.Location = new System.Drawing.Point(560, 480);
		this.btnInject.Name = "btnInject";
		this.btnInject.Size = new System.Drawing.Size(120, 30);
		this.btnInject.Text = "İNJEKT";
		this.btnInject.UseVisualStyleBackColor = true;
		this.btnInject.Click += new System.EventHandler(btnInject_Click);
		resources.ApplyResources(this.txtStatus, "txtStatus");
		this.txtStatus.Name = "txtStatus";
		resources.ApplyResources(this.txtPerHp, "txtPerHp");
		this.txtPerHp.BackColor = System.Drawing.Color.Transparent;
		this.txtPerHp.Name = "txtPerHp";
		resources.ApplyResources(this.txtPerMp, "txtPerMp");
		this.txtPerMp.BackColor = System.Drawing.Color.Transparent;
		this.txtPerMp.Name = "txtPerMp";
		resources.ApplyResources(this.txtPerExp, "txtPerExp");
		this.txtPerExp.BackColor = System.Drawing.Color.Transparent;
		this.txtPerExp.Name = "txtPerExp";
		this.groupBox3.Controls.Add(this.barExp);
		this.groupBox3.Controls.Add(this.barMp);
		this.groupBox3.Controls.Add(this.barHp);
		this.groupBox3.Controls.Add(this.txtPerExp);
		this.groupBox3.Controls.Add(this.txtPerMp);
		this.groupBox3.Controls.Add(this.txtPerHp);
		this.groupBox3.Controls.Add(this.txtStatus);
		resources.ApplyResources(this.groupBox3, "groupBox3");
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.TabStop = false;
		this.barExp.ForeColor = System.Drawing.Color.Orange;
		resources.ApplyResources(this.barExp, "barExp");
		this.barExp.Name = "barExp";
		this.barMp.ForeColor = System.Drawing.Color.Navy;
		resources.ApplyResources(this.barMp, "barMp");
		this.barMp.Name = "barMp";
		this.barHp.ForeColor = System.Drawing.Color.Red;
		resources.ApplyResources(this.barHp, "barHp");
		this.barHp.Name = "barHp";
		resources.ApplyResources(this.chkAlwaysOnTop, "chkAlwaysOnTop");
		this.chkAlwaysOnTop.Name = "chkAlwaysOnTop";
		this.chkAlwaysOnTop.UseVisualStyleBackColor = true;
		this.chkAlwaysOnTop.CheckedChanged += new System.EventHandler(chkAlwaysOnTop_CheckedChanged);
		this.timerPotion.Interval = 2000;
		this.timerPotion.Tick += new System.EventHandler(timerPotion_Tick);
		this.timerSupplyControl.Interval = 2500;
		this.timerSupplyControl.Tick += new System.EventHandler(timerSupplyControl_Tick);
		this.timerBackToCenter.Interval = 90;
		this.timerBackToCenter.Tick += new System.EventHandler(timerBackToCenter_Tick);
		this.timerAttackR.Interval = 1400;
		this.timerAttackR.Tick += new System.EventHandler(timerAttackR_Tick);
		this.timerParty.Interval = 1000;
		this.timerParty.Tick += new System.EventHandler(timerParty_Tick);
		this.notifyIcon1.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Info;
		resources.ApplyResources(this.notifyIcon1, "notifyIcon1");
		this.notifyIcon1.BalloonTipClosed += new System.EventHandler(notifyIcon1_BalloonTipClosed);
		this.notifyIcon1.BalloonTipShown += new System.EventHandler(notifyIcon1_BalloonTipShown);
		this.notifyIcon1.MouseClick += new System.Windows.Forms.MouseEventHandler(notifyIcon1_MouseClick);
		this.notifyIcon1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(notifyIcon1_MouseDoubleClick);
		this.btnHide.Location = new System.Drawing.Point(430, 480);
		this.btnHide.Name = "btnHide";
		this.btnHide.Size = new System.Drawing.Size(120, 30);
		this.btnHide.Text = "GİZLE";
		this.btnHide.UseVisualStyleBackColor = true;
		this.btnHide.Click += new System.EventHandler(btnHide_Click);
		resources.ApplyResources(this.btnSellItems, "btnSellItems");
		this.btnSellItems.Name = "btnSellItems";
		this.btnSellItems.UseVisualStyleBackColor = true;
		this.btnSellItems.Click += new System.EventHandler(btnSellItems_Click);
		resources.ApplyResources(this.chkDebug, "chkDebug");
		this.chkDebug.Name = "chkDebug";
		this.chkDebug.UseVisualStyleBackColor = true;
		this.chkDebug.CheckedChanged += new System.EventHandler(chkDebug_CheckedChanged);
		resources.ApplyResources(this.btnEnabled, "btnEnabled");
		this.btnEnabled.Name = "btnEnabled";
		this.btnEnabled.UseVisualStyleBackColor = true;
		this.btnEnabled.Click += new System.EventHandler(btnEnabled_Click_1);
		resources.ApplyResources(this.btnStartAttack, "btnStartAttack");
		this.btnStartAttack.Name = "btnStartAttack";
		this.btnStartAttack.UseVisualStyleBackColor = true;
		this.btnStartAttack.Click += new System.EventHandler(btnStartAttack_Click_1);
		resources.ApplyResources(this.btnTown, "btnTown");
		this.btnTown.Name = "btnTown";
		this.btnTown.UseVisualStyleBackColor = true;
		this.btnTown.Click += new System.EventHandler(btnTown_Click_1);
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		base.ClientSize = new System.Drawing.Size(720, 520);
		base.Controls.Add(this.Menu);
		base.Controls.Add(this.btnEnabled);
		base.Controls.Add(this.btnStartAttack);
		base.Controls.Add(this.btnTown);
		base.Controls.Add(this.btnHide);
		base.Controls.Add(this.btnInject);
		base.Controls.Add(this.txtWindowsName);
		base.Controls.Add(this.groupBox3);
		this.DoubleBuffered = true;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		base.MaximizeBox = false;
		base.Name = "Form1";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(Form1_FormClosing);
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(Form1_FormClosed);
		base.Load += new System.EventHandler(Form1_Load);
		this.Menu.ResumeLayout(false);
		this.tabGeneral.ResumeLayout(false);
		this.tabGeneral.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox10.ResumeLayout(false);
		this.groupBox10.PerformLayout();
		this.groupBox11.ResumeLayout(false);
		this.groupBox11.PerformLayout();
		this.tabAttack.ResumeLayout(false);
		this.groupBox1.ResumeLayout(false);
		this.groupTimedSkills.ResumeLayout(false);
		this.groupAttackSkills.ResumeLayout(false);
		this.groupAttackSkills.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtTarSelRange).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtDelay).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtAttackRange).EndInit();
		this.tabProtection.ResumeLayout(false);
		this.groupProtection.ResumeLayout(false);
		this.groupProtection.PerformLayout();
		this.groupSupply.ResumeLayout(false);
		this.groupSupply.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtBook).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtSellSlot).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtArrow).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtWolf).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtGodModeMp).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtMinorHeal).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtGodModeHp).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtEscape).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtPotMp).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtPotHp).EndInit();
		this.tabParty.ResumeLayout(false);
		this.groupBox7.ResumeLayout(false);
		this.groupBox7.PerformLayout();
		this.groupBox5.ResumeLayout(false);
		this.groupBox4.ResumeLayout(false);
		this.groupBox4.PerformLayout();
		this.groupBox6.ResumeLayout(false);
		this.tabPriestHeal.ResumeLayout(false);
		this.groupHeal.ResumeLayout(false);
		this.groupHeal.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtHeal).EndInit();
		this.tabPage2.ResumeLayout(false);
		this.tabPage1.ResumeLayout(false);
		this.tabMagicAnvil.ResumeLayout(false);
		this.groupBox8.ResumeLayout(false);
		this.groupBox8.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtUpgMaxDelay).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtUpgMinDelay).EndInit();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		base.ResumeLayout(false);
	}
}
