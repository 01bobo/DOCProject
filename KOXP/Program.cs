using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using KOXP.Constants;
using KOXP.Core.Processor;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace KOXP;

internal static class Program
{
	public const string CurrentVersion = "0.1";

	private static DateTime lastHeartbeat = DateTime.Now;

	private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

	private static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);

	private const uint SWP_NOSIZE = 1u;

	private const uint SWP_NOMOVE = 2u;

	private const int SW_HIDE = 0;

	public static Form1 MainForm { get; private set; }

	[DllImport("kernel32.dll")]
	private static extern IntPtr GetConsoleWindow();

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

	[STAThread]
	private static void Main(string[] args)
	{
		string[] args2 = args;
		Application.ApplicationExit += delegate
		{
		};
		AppDomain.CurrentDomain.ProcessExit += delegate
		{
			try
			{
				string path = $"C:\\Users\\Public\\DOC_Project_Instances\\{Process.GetCurrentProcess().Id}.txt";
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			}
			catch
			{
			}
		};
		Application.ThreadException += Application_ThreadException;
		AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
		IntPtr consoleWindow = GetConsoleWindow();
		ShowWindow(consoleWindow, 0);
		VersionManager.CheckVersion("0.1");
		Address.LoadPointers();
		Control.CheckForIllegalCrossThreadCalls = false;
		ApplicationConfiguration.Initialize();
		MainForm = new Form1();
		Task.Run(delegate
		{
			StartWebServer(args2);
		});
		Application.Run(MainForm);
	}

	private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
	{
		LogCrash(e.Exception);
	}

	private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		if (e.ExceptionObject is Exception ex)
		{
			LogCrash(ex);
		}
	}

	private static void LogCrash(Exception ex)
	{
		try
		{
			string path = "crash_log.txt";
			string contents = $"--- ÇÖKME RAPORU [{DateTime.Now}] ---\r\nHata Mesajı: {ex.Message}\r\nStackTrace: {ex.StackTrace}\r\n\r\n";
			File.AppendAllText(path, contents);
			MessageBox.Show("Beklenmedik bir hata oluştu ve log dosyasına kaydedildi.\n\nHata: " + ex.Message + "\nLütfen geliştiriciye 'crash_log.txt' dosyasını iletin.", "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Environment.Exit(1);
		}
		catch
		{
		}
	}

	private static void StartWebServer(string[] args)
	{
		WebApplicationBuilder webApplicationBuilder = WebApplication.CreateBuilder(args);
		webApplicationBuilder.Services.AddControllers();
		webApplicationBuilder.Services.AddEndpointsApiExplorer();
		webApplicationBuilder.WebHost.UseUrls("http://127.0.0.1:0");
		WebApplication app = webApplicationBuilder.Build();
		app.UseDefaultFiles();
		app.UseStaticFiles();
		app.MapControllers();
		app.MapGet("/api/heartbeat", (Func<IResult>)delegate
		{
			lastHeartbeat = DateTime.Now;
			return Results.Ok();
		});
		app.MapPost("/api/window/topmost", (Func<HttpContext, Task<IResult>>)async delegate(HttpContext context)
		{
			using StreamReader streamReader5 = new StreamReader(context.Request.Body);
			Dictionary<string, bool> dictionary7 = JsonSerializer.Deserialize<Dictionary<string, bool>>(await streamReader5.ReadToEndAsync());
			if (dictionary7 != null && dictionary7.TryGetValue("enabled", out var value4))
			{
				IntPtr intPtr = FindWindow(null, "DOC_Project v0.1");
				if (intPtr != IntPtr.Zero)
				{
					SetWindowPos(intPtr, value4 ? HWND_TOPMOST : HWND_NOTOPMOST, 0, 0, 0, 0, 3u);
					return Results.Ok(new
					{
						success = true
					});
				}
			}
			return Results.BadRequest();
		});
		app.MapGet("/api/windows", (Func<IResult>)delegate
		{
			List<string> data2 = (from p in Process.GetProcessesByName("KnightOnLine")
				select p.MainWindowTitle).ToList();
			return Results.Json(data2);
		});
		app.MapPost("/api/click/{controlName}", (Func<string, IResult>)delegate(string controlName)
		{
			string controlName5 = controlName;
			bool success3 = false;
			string errMsg = "Unknown";
			MainForm.Invoke(delegate
			{
				try
				{
					Control control5 = typeof(Form1).GetField(controlName5, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(MainForm) as Control;
					if (control5 is Button obj13)
					{
						MethodInfo method = typeof(ButtonBase).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic);
						if (method != null)
						{
							method.Invoke(obj13, new object[1] { EventArgs.Empty });
							success3 = true;
						}
						else
						{
							errMsg = "OnClick not found";
						}
					}
					else if (control5 is CheckBox checkBox3)
					{
						checkBox3.Checked = !checkBox3.Checked;
						success3 = true;
					}
					else
					{
						errMsg = "Control not found or not Supported";
					}
				}
				catch (Exception ex2)
				{
					errMsg = ex2.Message;
				}
			});
			return (!success3) ? Results.BadRequest(new
			{
				success = false,
				message = errMsg
			}) : Results.Ok(new
			{
				success = true
			});
		});
		app.MapPost("/api/multiclient/execute", (Func<HttpContext, Task<IResult>>)async delegate(HttpContext context)
		{
			using StreamReader streamReader4 = new StreamReader(context.Request.Body);
			Dictionary<string, string> dictionary6 = JsonSerializer.Deserialize<Dictionary<string, string>>(await streamReader4.ReadToEndAsync());
			if (dictionary6 != null && dictionary6.TryGetValue("command", out var cmd2))
			{
				if (cmd2 == "follow")
				{
					if (dictionary6.TryGetValue("x", out var value) && dictionary6.TryGetValue("y", out var value2) && float.TryParse(value, out var result2) && float.TryParse(value2, out var result3))
					{
						Functions.GoToTarget((int)result2, (int)result3);
					}
				}
				else if (cmd2 == "focus")
				{
					if (dictionary6.TryGetValue("targetId", out var value3) && int.TryParse(value3, out var result4))
					{
						Functions.SelectTarget(result4);
					}
				}
				else if (cmd2 == "dc")
				{
					Process process = Process.GetProcessesByName("KnightOnLine").FirstOrDefault();
					if (process != null)
					{
						try
						{
							process.Kill();
						}
						catch
						{
						}
					}
				}
				else
				{
					MainForm.Invoke(delegate
					{
						try
						{
							if (cmd2 == "start_attack")
							{
								if (typeof(Form1).GetField("btnStartAttack", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(MainForm) is Button button && button.Text.Equals("Atak baslat"))
								{
									typeof(ButtonBase).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(button, new object[1] { EventArgs.Empty });
								}
							}
							else if (cmd2 == "stop_attack")
							{
								if (typeof(Form1).GetField("btnStartAttack", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(MainForm) is Button button2 && button2.Text.Equals("Atak durdur"))
								{
									typeof(ButtonBase).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(button2, new object[1] { EventArgs.Empty });
								}
							}
							else if (cmd2 == "town" && typeof(Form1).GetField("btnTown", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(MainForm) is Button obj11)
							{
								typeof(ButtonBase).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(obj11, new object[1] { EventArgs.Empty });
							}
						}
						catch
						{
						}
					});
				}
				return Results.Ok(new
				{
					success = true
				});
			}
			return Results.BadRequest();
		});
		app.MapPost("/api/multiclient/broadcast", (Func<HttpContext, Task<IResult>>)async delegate(HttpContext context)
		{
			using StreamReader streamReader3 = new StreamReader(context.Request.Body);
			Dictionary<string, string> dictionary5 = JsonSerializer.Deserialize<Dictionary<string, string>>(await streamReader3.ReadToEndAsync());
			if (dictionary5 != null && dictionary5.TryGetValue("command", out var cmd))
			{
				int successCount = 0;
				try
				{
					string path = "C:\\Users\\Public\\DOC_Project_Instances";
					if (Directory.Exists(path))
					{
						string[] files = Directory.GetFiles(path, "*.txt");
						int myPid = Process.GetCurrentProcess().Id;
						using HttpClient client = new HttpClient();
						client.Timeout = TimeSpan.FromSeconds(2.0);
						string[] array3 = files;
						foreach (string path2 in array3)
						{
							string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path2);
							if (int.TryParse(fileNameWithoutExtension, out var result) && result != myPid)
							{
								try
								{
									string text4 = File.ReadAllText(path2).Trim();
									StringContent content = new StringContent(JsonSerializer.Serialize(new
									{
										command = cmd
									}), Encoding.UTF8, "application/json");
									await client.PostAsync(text4 + "/api/multiclient/execute", content);
									successCount++;
								}
								catch
								{
								}
							}
						}
					}
				}
				catch
				{
				}
				return Results.Ok(new
				{
					success = true,
					sentTo = successCount
				});
			}
			return Results.BadRequest();
		});
		app.MapPost("/api/set/{controlName}", (Func<string, HttpContext, Task<IResult>>)async delegate(string controlName, HttpContext context)
		{
			string controlName4 = controlName;
			using StreamReader streamReader2 = new StreamReader(context.Request.Body);
			Dictionary<string, JsonElement> dictionary4 = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(await streamReader2.ReadToEndAsync());
			if (dictionary4 != null && dictionary4.TryGetValue("value", out var valueObj))
			{
				bool success2 = false;
				MainForm.Invoke(delegate
				{
					if (typeof(Form1).GetField(controlName4, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(MainForm) is Control control4)
					{
						try
						{
							if (control4 is CheckBox checkBox2)
							{
								checkBox2.Checked = valueObj.GetBoolean();
							}
							else if (control4 is NumericUpDown numericUpDown2)
							{
								numericUpDown2.Value = valueObj.GetDecimal();
							}
							else if (control4 is ComboBox comboBox2)
							{
								comboBox2.Text = valueObj.GetString();
							}
							else if (control4 is TextBox textBox2)
							{
								textBox2.Text = valueObj.GetString();
							}
							else if (control4 is Label label3)
							{
								label3.Text = valueObj.GetString();
							}
							success2 = true;
						}
						catch
						{
						}
					}
				});
				return success2 ? Results.Ok(new
				{
					success = true
				}) : Results.BadRequest();
			}
			return Results.BadRequest();
		});
		app.MapGet("/api/sync", (Func<IResult>)delegate
		{
			Dictionary<string, object> controls = new Dictionary<string, object>();
			MainForm.Invoke(delegate
			{
				FieldInfo[] fields2 = typeof(Form1).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				FieldInfo[] array2 = fields2;
				foreach (FieldInfo fieldInfo2 in array2)
				{
					if (fieldInfo2.GetValue(MainForm) is Control control3)
					{
						try
						{
							if (control3 is CheckBox checkBox)
							{
								controls[fieldInfo2.Name] = checkBox.Checked;
							}
							else if (control3 is NumericUpDown numericUpDown)
							{
								controls[fieldInfo2.Name] = numericUpDown.Value;
							}
							else if (control3 is ComboBox comboBox)
							{
								controls[fieldInfo2.Name] = comboBox.Text;
							}
							else if (control3 is TextBox textBox)
							{
								controls[fieldInfo2.Name] = textBox.Text;
							}
						}
						catch
						{
						}
					}
				}
			});
			return Results.Json(controls);
		});
		app.MapGet("/api/inventory", (Func<IResult>)delegate
		{
			List<object> list2 = new List<object>();
			try
			{
				for (int l = 0; l < 42; l++)
				{
					int itemId = InventoryFunctions.GetItemId(l);
					if (itemId > 0)
					{
						list2.Add(new
						{
							slot = l,
							id = itemId,
							name = InventoryFunctions.GetInventoryItemName(l),
							count = InventoryFunctions.CheckItemCount(l),
							durability = InventoryFunctions.GetItemDurability(l)
						});
					}
				}
			}
			catch
			{
			}
			return Results.Json(list2);
		});
		app.MapGet("/api/sniff", (Func<IResult>)delegate
		{
			string[] data;
			lock (Form1.WebPacketQueue)
			{
				data = Form1.WebPacketQueue.ToArray();
			}
			return Results.Json(data);
		});
		app.MapGet("/api/status", (Func<IResult>)delegate
		{
			int hp = 0;
			int mp = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			string text3 = "Yok";
			string attackTime = "0";
			string totalTime = "0";
			string charName = "BİLİNMİYOR";
			string x = "0";
			string y = "0";
			int coin = 0;
			try
			{
				num2 = CharFunctions.GetHp();
				num3 = CharFunctions.GetMaxHp();
				if (num3 > 0)
				{
					hp = num2 * 100 / num3;
				}
				num4 = CharFunctions.GetMp();
				num5 = CharFunctions.GetMaxMp();
				if (num5 > 0)
				{
					mp = num4 * 100 / num5;
				}
				x = CharFunctions.GetX().ToString();
				y = CharFunctions.GetY().ToString();
				text3 = CharFunctions.TargetName();
				coin = CharFunctions.GetCoin();
			}
			catch
			{
			}
			MainForm.Invoke(delegate
			{
				try
				{
					FieldInfo field = typeof(Form1).GetField("txtAttackTime", BindingFlags.Instance | BindingFlags.NonPublic);
					FieldInfo field2 = typeof(Form1).GetField("txtTotalTime", BindingFlags.Instance | BindingFlags.NonPublic);
					if (field?.GetValue(MainForm) is Label label)
					{
						attackTime = label.Text;
					}
					if (field2?.GetValue(MainForm) is Label label2)
					{
						totalTime = label2.Text;
					}
					if (!string.IsNullOrEmpty(MainForm.Text) && MainForm.Text.Contains("["))
					{
						charName = MainForm.Text.Replace("[", "").Replace("]", "");
					}
				}
				catch
				{
				}
			});
			int targetHp = 0;
			int targetMaxHp = 0;
			int killCount = Functions.KillCount;
			if (!string.IsNullOrEmpty(text3) && text3 != "YOK")
			{
				int targetBase = Functions.GetTargetBase(CharFunctions.GetTargetId());
				if (targetBase > 0)
				{
					targetHp = CharFunctions.GetTargetHealth(targetBase);
					targetMaxHp = CharFunctions.GetTargetMaxHealth(targetBase);
				}
			}
			return Results.Json(new
			{
				hp = hp,
				mp = mp,
				currentHp = num2,
				maxHp = num3,
				currentMp = num4,
				maxMp = num5,
				exp = 0,
				target = text3,
				targetHp = targetHp,
				targetMaxHp = targetMaxHp,
				killCount = killCount,
				attackTime = attackTime,
				totalTime = totalTime,
				x = x,
				y = y,
				charName = charName,
				coin = coin
			});
		});
		app.MapGet("/api/list/{controlName}", (Func<string, IResult>)delegate(string controlName)
		{
			string controlName3 = controlName;
			List<object> list = new List<object>();
			MainForm.Invoke(delegate
			{
				Control control2 = typeof(Form1).GetField(controlName3, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(MainForm) as Control;
				if (control2 is CheckedListBox checkedListBox2)
				{
					for (int j = 0; j < checkedListBox2.Items.Count; j++)
					{
						list.Add(new
						{
							text = checkedListBox2.Items[j].ToString(),
							index = j,
							checkedState = checkedListBox2.GetItemChecked(j)
						});
					}
				}
				else if (control2 is ListBox listBox)
				{
					for (int k = 0; k < listBox.Items.Count; k++)
					{
						list.Add(new
						{
							text = listBox.Items[k].ToString(),
							index = k
						});
					}
				}
			});
			return Results.Json(list);
		});
		app.MapPost("/api/list/{controlName}", (Func<string, HttpContext, Task<IResult>>)async delegate(string controlName, HttpContext context)
		{
			string controlName2 = controlName;
			using StreamReader streamReader = new StreamReader(context.Request.Body);
			Dictionary<string, JsonElement> dictionary3 = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(await streamReader.ReadToEndAsync());
			if (dictionary3 != null && dictionary3.TryGetValue("index", out var idxObj) && dictionary3.TryGetValue("checked", out var chkObj))
			{
				bool success = false;
				MainForm.Invoke(delegate
				{
					Control control = typeof(Form1).GetField(controlName2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(MainForm) as Control;
					if (control is CheckedListBox checkedListBox)
					{
						try
						{
							int @int = idxObj.GetInt32();
							bool boolean = chkObj.GetBoolean();
							checkedListBox.SetItemChecked(@int, boolean);
							success = true;
						}
						catch
						{
						}
					}
				});
				return success ? Results.Ok() : Results.BadRequest();
			}
			return Results.BadRequest();
		});
		app.MapGet("/api/addresses", (Func<IResult>)delegate
		{
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			FieldInfo[] fields = typeof(Address).GetFields(BindingFlags.Static | BindingFlags.Public);
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo in array)
			{
				if (fieldInfo.FieldType == typeof(int))
				{
					int num = (int)(fieldInfo.GetValue(null) ?? ((object)0));
					dictionary2[fieldInfo.Name] = num.ToString("X");
				}
			}
			return Results.Json(dictionary2);
		});
		app.MapPost("/api/addresses", (Func<HttpContext, Task<IResult>>)async delegate(HttpContext context)
		{
			using StreamReader reader = new StreamReader(context.Request.Body);
			Dictionary<string, string> dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(await reader.ReadToEndAsync());
			if (dictionary != null)
			{
				Address.SavePointers(dictionary);
				return Results.Ok(new
				{
					success = true
				});
			}
			return Results.BadRequest();
		});
		app.Lifetime.ApplicationStarted.Register(delegate
		{
			IServer requiredService = app.Services.GetRequiredService<IServer>();
			string text = requiredService.Features.Get<IServerAddressesFeature>()?.Addresses.FirstOrDefault() ?? "http://127.0.0.1:0";
			text = text.Replace("[::]", "127.0.0.1").Replace("0.0.0.0", "127.0.0.1");
			try
			{
				string text2 = "C:\\Users\\Public\\DOC_Project_Instances";
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				File.WriteAllText($"{text2}\\{Process.GetCurrentProcess().Id}.txt", text);
			}
			catch
			{
			}
			OpenBrowser(text);
		});
		try
		{
			DOC_Project.PointerScanner.PointerScannerService psSvc = new(
                new DOC_Project.PointerScanner.PointerProfileStore(Path.Combine(AppContext.BaseDirectory, "pointers.json")),
                new DOC_Project.PointerScanner.DumpAnalyzer(),
                Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "DOCProject", "Dump")));
            DOC_Project.PointerScanner.PointerScannerEndpoints.MapPointerScannerEndpoints(app, psSvc);
            app.Run();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Web sunucusu başlatılamadı.\n\nHata: " + ex.Message, "Port Çakışması", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Environment.Exit(0);
		}
	}

	private static void OpenBrowser(string url)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = "chrome.exe",
				Arguments = "--app=" + url,
				UseShellExecute = true
			});
		}
		catch
		{
			try
			{
				Process.Start(new ProcessStartInfo(url)
				{
					UseShellExecute = true
				});
			}
			catch
			{
				if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
				{
					url = url.Replace("&", "^&");
					Process.Start(new ProcessStartInfo("cmd", "/c start " + url)
					{
						CreateNoWindow = true
					});
				}
			}
		}
	}
}
