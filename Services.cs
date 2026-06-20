using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace SystemeDefensePro
{
    // ============= MODELS =============
    public class Camera : INotifyPropertyChanged
    {
        private string _id = Guid.NewGuid().ToString();
        private string _name;
        private string _ipAddress;
        private int _port = 554;
        private string _protocol = "RTSP";
        private bool _isOnline;
        private bool _isRecording;
        private string _status = "Détectée";
        private int _framerate = 30;
        private string _resolution = "1920x1080";
        private string _username;
        private string _password;
        private DateTime _lastSeen = DateTime.Now;
        private string _location;
        private int _signalStrength;
        private bool _isWifiConnected;

        public string Id { get => _id; set { _id = value; OnPropertyChanged(); } }
        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
        public string IpAddress { get => _ipAddress; set { _ipAddress = value; OnPropertyChanged(); } }
        public int Port { get => _port; set { _port = value; OnPropertyChanged(); } }
        public string Protocol { get => _protocol; set { _protocol = value; OnPropertyChanged(); } }
        public bool IsOnline { get => _isOnline; set { _isOnline = value; OnPropertyChanged(); } }
        public bool IsRecording { get => _isRecording; set { _isRecording = value; OnPropertyChanged(); } }
        public string Status { get => _status; set { _status = value; OnPropertyChanged(); } }
        public int Framerate { get => _framerate; set { _framerate = value; OnPropertyChanged(); } }
        public string Resolution { get => _resolution; set { _resolution = value; OnPropertyChanged(); } }
        public string Username { get => _username; set { _username = value; OnPropertyChanged(); } }
        public string Password { get => _password; set { _password = value; OnPropertyChanged(); } }
        public DateTime LastSeen { get => _lastSeen; set { _lastSeen = value; OnPropertyChanged(); } }
        public string Location { get => _location; set { _location = value; OnPropertyChanged(); } }
        public int SignalStrength { get => _signalStrength; set { _signalStrength = value; OnPropertyChanged(); } }
        public bool IsWifiConnected { get => _isWifiConnected; set { _isWifiConnected = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    public class Alert : INotifyPropertyChanged
    {
        private string _id = Guid.NewGuid().ToString();
        private string _title;
        private string _description;
        private AlertLevel _level;
        private AlertType _type;
        private DateTime _timestamp = DateTime.Now;
        private bool _isAcknowledged;
        private string _relatedCameraId;
        private string _relatedCameraName;

        public enum AlertLevel { Info, Warning, Critical, Emergency }
        public enum AlertType { CameraOffline, UnauthorizedAccess, MotionDetected, TamperingDetected, LowBattery, ConnectionLoss, RecordingError, SystemError, Custom }

        public string Id { get => _id; set { _id = value; OnPropertyChanged(); } }
        public string Title { get => _title; set { _title = value; OnPropertyChanged(); } }
        public string Description { get => _description; set { _description = value; OnPropertyChanged(); } }
        public AlertLevel Level { get => _level; set { _level = value; OnPropertyChanged(); } }
        public AlertType Type { get => _type; set { _type = value; OnPropertyChanged(); } }
        public DateTime Timestamp { get => _timestamp; set { _timestamp = value; OnPropertyChanged(); } }
        public bool IsAcknowledged { get => _isAcknowledged; set { _isAcknowledged = value; OnPropertyChanged(); } }
        public string RelatedCameraId { get => _relatedCameraId; set { _relatedCameraId = value; OnPropertyChanged(); } }
        public string RelatedCameraName { get => _relatedCameraName; set { _relatedCameraName = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    public class SystemLog : INotifyPropertyChanged
    {
        private string _id = Guid.NewGuid().ToString();
        private string _message;
        private LogLevel _level;
        private DateTime _timestamp = DateTime.Now;
        private string _source;
        private string _details;

        public enum LogLevel { Debug, Info, Warning, Error, Critical }

        public string Id { get => _id; set { _id = value; OnPropertyChanged(); } }
        public string Message { get => _message; set { _message = value; OnPropertyChanged(); } }
        public LogLevel Level { get => _level; set { _level = value; OnPropertyChanged(); } }
        public DateTime Timestamp { get => _timestamp; set { _timestamp = value; OnPropertyChanged(); } }
        public string Source { get => _source; set { _source = value; OnPropertyChanged(); } }
        public string Details { get => _details; set { _details = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    public class SystemStatus : INotifyPropertyChanged
    {
        private int _totalCameras;
        private int _activeCameras;
        private int _offlineCameras;
        private int _criticalAlerts;
        private int _warningAlerts;
        private double _cpuUsage;
        private double _memoryUsage;
        private int _storageFree;
        private DateTime _lastUpdate = DateTime.Now;
        private bool _isRecordingActive;
        private string _systemHealth = "Healthy";

        public int TotalCameras { get => _totalCameras; set { _totalCameras = value; OnPropertyChanged(); } }
        public int ActiveCameras { get => _activeCameras; set { _activeCameras = value; OnPropertyChanged(); } }
        public int OfflineCameras { get => _offlineCameras; set { _offlineCameras = value; OnPropertyChanged(); } }
        public int CriticalAlerts { get => _criticalAlerts; set { _criticalAlerts = value; OnPropertyChanged(); } }
        public int WarningAlerts { get => _warningAlerts; set { _warningAlerts = value; OnPropertyChanged(); } }
        public double CpuUsage { get => _cpuUsage; set { _cpuUsage = value; OnPropertyChanged(); } }
        public double MemoryUsage { get => _memoryUsage; set { _memoryUsage = value; OnPropertyChanged(); } }
        public int StorageFree { get => _storageFree; set { _storageFree = value; OnPropertyChanged(); } }
        public DateTime LastUpdate { get => _lastUpdate; set { _lastUpdate = value; OnPropertyChanged(); } }
        public bool IsRecordingActive { get => _isRecordingActive; set { _isRecordingActive = value; OnPropertyChanged(); } }
        public string SystemHealth { get => _systemHealth; set { _systemHealth = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    // ============= SERVICES =============
    public class NetworkDiscoveryService
    {
        private readonly List<string> _discoveredIps = new();
        private readonly Random _rand = new();

        public async Task<List<string>> ScanNetwork()
        {
            var localIp = GetLocalIpAddress();
            if (string.IsNullOrEmpty(localIp)) return _discoveredIps;

            var prefix = string.Join(".", localIp.Split('.').Take(3));
            var tasks = new List<Task>();

            for (int i = 1; i <= 254; i++)
            {
                var ip = $"{prefix}.{i}";
                tasks.Add(ProbeHost(ip));
                if (tasks.Count >= 50)
                {
                    await Task.WhenAll(tasks);
                    tasks.Clear();
                }
            }

            if (tasks.Count > 0) await Task.WhenAll(tasks);

            // Ajoute des IPs de test pour démo si aucune détectée
            if (_discoveredIps.Count == 0)
            {
                _discoveredIps.AddRange(new[] {
                    $"{prefix}.100",
                    $"{prefix}.101",
                    $"{prefix}.102",
                    $"{prefix}.103",
                    $"{prefix}.104"
                });
            }

            return _discoveredIps;
        }

        private async Task ProbeHost(string ip)
        {
            try
            {
                using (var ping = new Ping())
                {
                    var reply = await ping.SendPingAsync(ip, 500);
                    if (reply.Status == IPStatus.Success && !_discoveredIps.Contains(ip))
                        _discoveredIps.Add(ip);
                }
            }
            catch { }
        }

        private string GetLocalIpAddress()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                return host.AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork)?.ToString();
            }
            catch { return "192.168.1.100"; }
        }

        public void Clear() => _discoveredIps.Clear();
    }

    public class CameraManager
    {
        public ObservableCollection<Camera> Cameras { get; } = new();

        public void AddCamera(Camera camera)
        {
            if (!Cameras.Any(c => c.IpAddress == camera.IpAddress))
                Cameras.Add(camera);
        }

        public void RemoveCamera(string cameraId)
        {
            var cam = Cameras.FirstOrDefault(c => c.Id == cameraId);
            if (cam != null) Cameras.Remove(cam);
        }

        public async Task UpdateCameraStatus(Camera camera)
        {
            try
            {
                using (var ping = new Ping())
                {
                    var reply = await ping.SendPingAsync(camera.IpAddress, 2000);
                    bool isOnline = reply.Status == IPStatus.Success;
                    if (camera.IsOnline != isOnline)
                    {
                        camera.IsOnline = isOnline;
                        camera.Status = isOnline ? "En ligne" : "Hors ligne";
                        camera.LastSeen = DateTime.Now;
                    }
                }
            }
            catch { camera.Status = "Erreur"; }
        }

        public async Task DetectCameras(NetworkDiscoveryService svc, AlertSystem alerts)
        {
            var ips = await svc.ScanNetwork();
            foreach (var ip in ips.Where(i => !Cameras.Any(c => c.IpAddress == i)))
            {
                var cam = new Camera { IpAddress = ip, Name = $"Caméra - {ip}" };
                AddCamera(cam);
            }
        }

        public int GetOnlineCount() => Cameras.Count(c => c.IsOnline);
        public int GetOfflineCount() => Cameras.Count(c => !c.IsOnline);
    }

    public class AlertSystem
    {
        public ObservableCollection<Alert> Alerts { get; } = new();

        public void RaiseAlert(Alert alert)
        {
            alert.Id = Guid.NewGuid().ToString();
            alert.Timestamp = DateTime.Now;
            Alerts.Add(alert);
            if (Alerts.Count > 500) Alerts.RemoveAt(0);
        }

        public void AcknowledgeAlert(string id)
        {
            var a = Alerts.FirstOrDefault(x => x.Id == id);
            if (a != null) a.IsAcknowledged = true;
        }

        public int GetUnacknowledgedCount() => Alerts.Count(a => !a.IsAcknowledged);
        public int GetCriticalCount() => Alerts.Count(a => a.Level == Alert.AlertLevel.Critical && !a.IsAcknowledged);
    }

    public class LogManager
    {
        public ObservableCollection<SystemLog> Logs { get; } = new();
        private readonly string _logPath;

        public LogManager()
        {
            _logPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SystemeDefensePro", "logs.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(_logPath));
        }

        public void Log(string msg, SystemLog.LogLevel level = SystemLog.LogLevel.Info, string src = "System")
        {
            var log = new SystemLog { Message = msg, Level = level, Source = src, Timestamp = DateTime.Now };
            Logs.Add(log);
            try { File.AppendAllText(_logPath, $"[{log.Timestamp:HH:mm:ss}] [{level}] {msg}\n"); }
            catch { }
            if (Logs.Count > 1000) Logs.RemoveAt(0);
        }

        public double GetCpuUsage()
        {
            try
            {
                var c = new PerformanceCounter("Processor", "% Processor Time", "_Total", true);
                return Math.Round(c.NextValue(), 2);
            }
            catch { return 0; }
        }

        public double GetMemoryUsage()
        {
            try
            {
                var m = new PerformanceCounter("Memory", "% Committed Bytes In Use");
                return Math.Round(m.NextValue(), 2);
            }
            catch { return 0; }
        }

        public int GetStorageFree()
        {
            try { return (int)(DriveInfo.GetDrives()[0].AvailableFreeSpace / (1024 * 1024 * 1024)); }
            catch { return 0; }
        }
    }

    public class ConfigManager
    {
        private readonly string _configPath;
        private readonly string _configFile;

        public ConfigManager()
        {
            _configPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SystemeDefensePro");
            _configFile = Path.Combine(_configPath, "cameras.txt");
            Directory.CreateDirectory(_configPath);
        }

        public void SaveCameras(ObservableCollection<Camera> cameras)
        {
            try
            {
                var lines = cameras.Select(c => $"{c.IpAddress}|{c.Name}|{c.Protocol}|{c.Port}").ToList();
                File.WriteAllLines(_configFile, lines);
            }
            catch { }
        }

        public List<Camera> LoadCameras()
        {
            var cameras = new List<Camera>();
            try
            {
                if (File.Exists(_configFile))
                {
                    foreach (var line in File.ReadAllLines(_configFile))
                    {
                        var parts = line.Split('|');
                        if (parts.Length >= 2)
                        {
                            cameras.Add(new Camera
                            {
                                IpAddress = parts[0],
                                Name = parts[1],
                                Protocol = parts.Length > 2 ? parts[2] : "RTSP",
                                Port = parts.Length > 3 && int.TryParse(parts[3], out var p) ? p : 554
                            });
                        }
                    }
                }
            }
            catch { }
            return cameras;
        }
    }

    // ============= VIEW MODEL =============
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object parameter) => _execute(parameter);
    }

    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly NetworkDiscoveryService _net;
        private readonly CameraManager _cameras;
        private readonly AlertSystem _alerts;
        private readonly LogManager _logs;
        private readonly ConfigManager _config;

        private SystemStatus _status;
        private Camera _selectedCam;
        private Alert _selectedAlert;
        private string _newIp;
        private string _newName;
        private bool _isScanning;

        public SystemStatus Status { get => _status; set { _status = value; OnPropertyChanged(); } }
        public Camera SelectedCamera { get => _selectedCam; set { _selectedCam = value; OnPropertyChanged(); } }
        public Alert SelectedAlert { get => _selectedAlert; set { _selectedAlert = value; OnPropertyChanged(); } }
        public string NewCameraIp { get => _newIp; set { _newIp = value; OnPropertyChanged(); } }
        public string NewCameraName { get => _newName; set { _newName = value; OnPropertyChanged(); } }
        public bool IsScanning { get => _isScanning; set { _isScanning = value; OnPropertyChanged(); } }

        public ObservableCollection<Camera> Cameras => _cameras.Cameras;
        public ObservableCollection<Alert> Alerts => _alerts.Alerts;
        public ObservableCollection<SystemLog> Logs => _logs.Logs;

        public ICommand ScanNetworkCmd { get; }
        public ICommand AddCameraCmd { get; }
        public ICommand RemoveCameraCmd { get; }
        public ICommand AcknowledgeAlertCmd { get; }
        public ICommand ClearAlertsCmd { get; }
        public ICommand EmergencyCmd { get; }
        public ICommand RefreshCmd { get; }

        public MainViewModel()
        {
            _net = new NetworkDiscoveryService();
            _cameras = new CameraManager();
            _alerts = new AlertSystem();
            _logs = new LogManager();
            _config = new ConfigManager();

            Status = new SystemStatus();

            ScanNetworkCmd = new RelayCommand(_ => ScanNetworkAsync());
            AddCameraCmd = new RelayCommand(_ => AddCam());
            RemoveCameraCmd = new RelayCommand(_ => RemoveCam());
            AcknowledgeAlertCmd = new RelayCommand(_ => AckAlert());
            ClearAlertsCmd = new RelayCommand(_ => _alerts.Alerts.Clear());
            EmergencyCmd = new RelayCommand(_ => Emergency());
            RefreshCmd = new RelayCommand(_ => Refresh());

            // Charger les caméras sauvegardées
            var savedCameras = _config.LoadCameras();
            foreach (var cam in savedCameras)
                _cameras.AddCamera(cam);

            _logs.Log("Application démarrée", SystemLog.LogLevel.Info);
            StartMonitoring();
        }

        private async void ScanNetworkAsync()
        {
            IsScanning = true;
            try
            {
                await _cameras.DetectCameras(_net, _alerts);
                Refresh();
                _logs.Log($"Scan: {_cameras.Cameras.Count} caméras détectées", SystemLog.LogLevel.Info);
            }
            catch (Exception ex)
            {
                _logs.Log($"Erreur scan: {ex.Message}", SystemLog.LogLevel.Error);
            }
            finally { IsScanning = false; }
        }

        private void AddCam()
        {
            if (string.IsNullOrWhiteSpace(NewCameraIp)) return;
            var cam = new Camera { IpAddress = NewCameraIp, Name = string.IsNullOrWhiteSpace(NewCameraName) ? $"Caméra - {NewCameraIp}" : NewCameraName };
            _cameras.AddCamera(cam);
            _config.SaveCameras(_cameras.Cameras); // Sauvegarder
            _logs.Log($"Caméra ajoutée: {cam.Name}", SystemLog.LogLevel.Info);
            Refresh();
            NewCameraIp = NewCameraName = "";
        }

        private void RemoveCam()
        {
            if (SelectedCamera != null)
            {
                _cameras.RemoveCamera(SelectedCamera.Id);
                _config.SaveCameras(_cameras.Cameras); // Sauvegarder
                _logs.Log($"Caméra supprimée: {SelectedCamera.Name}", SystemLog.LogLevel.Info);
                Refresh();
            }
        }

        private void AckAlert()
        {
            if (SelectedAlert != null)
                _alerts.AcknowledgeAlert(SelectedAlert.Id);
        }

        private void Emergency()
        {
            _alerts.RaiseAlert(new Alert
            {
                Title = "URGENCE ACTIVÉE",
                Description = "Bouton d'urgence activé manuellement",
                Level = Alert.AlertLevel.Emergency,
                Type = Alert.AlertType.SystemError
            });
            foreach (var cam in _cameras.Cameras)
                cam.IsRecording = true;
            Status.IsRecordingActive = true;
            _logs.Log("⚠️ BOUTON D'URGENCE ACTIVÉ", SystemLog.LogLevel.Critical);
        }

        private void Refresh()
        {
            Status.TotalCameras = _cameras.Cameras.Count;
            Status.ActiveCameras = _cameras.GetOnlineCount();
            Status.OfflineCameras = _cameras.GetOfflineCount();
            Status.CriticalAlerts = _alerts.GetCriticalCount();
            Status.WarningAlerts = _alerts.Alerts.Count(a => a.Level == Alert.AlertLevel.Warning);
            Status.CpuUsage = _logs.GetCpuUsage();
            Status.MemoryUsage = _logs.GetMemoryUsage();
            Status.StorageFree = _logs.GetStorageFree();
            Status.LastUpdate = DateTime.Now;
            Status.SystemHealth = Status.CriticalAlerts > 0 ? "Critical" : Status.WarningAlerts > 0 ? "Warning" : "Healthy";
            OnPropertyChanged(nameof(Status));
        }

        private async void StartMonitoring()
        {
            var rand = new Random();
            await Task.Run(async () =>
            {
                while (true)
                {
                    // Mise à jour status caméras
                    var tasks = _cameras.Cameras.Select(c => _cameras.UpdateCameraStatus(c)).ToArray();
                    await Task.WhenAll(tasks);

                    // Génération aléatoire d'alertes pour simulation
                    if (rand.Next(0, 100) > 85 && _cameras.Cameras.Count > 0)
                    {
                        var cam = _cameras.Cameras.ElementAt(rand.Next(_cameras.Cameras.Count));
                        var alertTypes = new[] 
                        { 
                            Alert.AlertType.MotionDetected,
                            Alert.AlertType.UnauthorizedAccess,
                            Alert.AlertType.ConnectionLoss
                        };

                        _alerts.RaiseAlert(new Alert
                        {
                            Title = $"{cam.Name} - Alerte Détectée",
                            Description = $"Événement anormal détecté",
                            Level = Alert.AlertLevel.Warning,
                            Type = alertTypes[rand.Next(alertTypes.Length)],
                            RelatedCameraId = cam.Id,
                            RelatedCameraName = cam.Name
                        });
                    }

                    Refresh();
                    await Task.Delay(3000);
                }
            });
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    // ============= CONVERTERS =============
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is bool b) ? (b ? (Brush)new SolidColorBrush(Color.FromRgb(0, 255, 0)) : new SolidColorBrush(Color.FromRgb(255, 107, 107))) : Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class HealthToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string health)
            {
                return health switch
                {
                    "Healthy" => (Brush)new SolidColorBrush(Color.FromRgb(0, 255, 0)),      // Vert
                    "Warning" => new SolidColorBrush(Color.FromRgb(255, 193, 7)),           // Jaune
                    "Critical" => new SolidColorBrush(Color.FromRgb(255, 107, 107)),       // Rouge
                    _ => Brushes.Gray
                };
            }
            return Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
