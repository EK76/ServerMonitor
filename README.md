# Server Monitor


The purpose of this project was to build a file server for storing our files (documents, pictures, videos, project files, etc.) and to monitor the CPU and hard disk temperatures using a Visual Studio C# application
and an OLED display. The CPU and hard disk temperatures are read using a Python script. The same script also sends data to an OLED display and, through an MQTT service, to other devices on the same network. Additionally, 
it saves temperature data to a MySQL database every hour. The system stores temperature data for up to seven days, which can be viewed using the Visual Studio C# application.


The file server is a Raspberry Pi 5 running the Debian GNU/Linux 13 (Trixie) operating system.
I selected a Western Digital Blue SN5100 1 TB SSD NVMe for both the operating system and file storage. The Python script is located in the Python folder within this project. The installed Python version is 3.13.5.

To read the hard disk temperatures, you can install Smartmontools, for example.
```
sudo apt install smartmontools
```
To read the CPU temperature, use the data from the /sys/class/thermal/thermal_zone0/temp file with help of commando cat.

### MQTT

MQTT (Message Queuing Telemetry Transport)
It is a lightweight, publish-subscribe network protocol designed for machine-to-machine (M2M) communication and the Internet of Things (IoT). 
It is ideal for low-bandwidth, high-latency, or unreliable networks, making it the standard for connecting remote devices, sensors, 
and mobile applications with minimal power consumption. More info about [MQTT](https://en.wikipedia.org/wiki/MQTT).

### MQTT broker installation.

Here is a short description how to install your own broker, in this case I have chosen Mosquitto, which can be used to send MQTT messages from the Raspberry Pi 5 device to another device. 
```
sudo apt install mosquitto-clients
sudo apt install mosquitto
```
Then start using Mosquitto by typing.
```
sudo systemctl start mosquitto
```
Optionally if you wan't that the Mosquitto service starts automatically when device boots, then type.
```
sudo systemctl enable mosquitto
```
### Python MQTT library installation.
This project uses the Paho MQTT library for MQTT communication.
```
pip install paho-mqtt
```
These two lines are included in the Python script to send MQTT messages to other devices.
```
broker = "Filestorage"
topic = "tempdata"
```
The Visual Studio C# application subscribes to MQTT topics and receives messages sent by Raspberry PI 5 device.

The following hardware components were used in this project:

- Raspberry Pi 5
- Raspberry Pi 5 case with an integrated M.2 board
- 1.3-inch OLED display
- NVMe M.2 SSD for operating system and file storage

For this project, I have selected the Argon ONE V5 M.2 Case for the Raspberry Pi 5 device.<br />
<img width="200" height="300" alt="Screenshot 2026-12-01 151755" src="https://github.com/user-attachments/assets/1569ef4e-8beb-442f-b91a-67747ef58575" />

### 1.3" OLED display.

<img width="263" height="285" alt="oled" src="https://github.com/user-attachments/assets/8c84f64e-cf72-41dd-84b8-30bb26221663" />

This OLED (organic light-emitting diode) display module combines bright white and deep blue colors to provide a sharp 128×64 pixel resolution. 
Its 1.3-inch display is ideal for a wide range of applications, providing a clear and sharp image even in small devices. 
The module uses the IIC communication protocol. IIC communication (also written as I²C or I2C) stands for Inter-Integrated Circuit,
a popular two-wire serial communication protocol used to connect low-speed peripheral chips, sensors, and displays to microcontrollers
 
Information about IIC protocol's function.
- Uses two shared signal lines: SDA (Serial Data Line) to send data, and SCL (Serial Clock Line) to keep the timing synced.
- Operates with a controller (master) device that directs traffic and a peripheral (slave) device that responds.
- Each slave device has a unique address. The master calls this address so only the correct part listens.
- Built-in acknowledgment bits tell the master if data arrived safely.

Connection between Raspberry PI5 and the oled display.

- The oled display's SDA pin is connected to SDA pin (GPIO2) on the Raspberry Pi5.
- The oled display's SCL pin is connected to SCL pin (GPIO3) on the Raspberry Pi5.
- The oled display's VCC pin is connected to 5V pin on the Raspberry Pi5.
- The oled display's GND pin is connected to ground on the Raspberry Pi5.

Before you can use this oled display with Raspberry PI 5, you must activate I2C.

- Type sudo raspi-config and press Enter in a terminal window.
- Use the arrow keys to select 3 Interface Options or 5 Interfacing Options (depending on your OS version) and press Enter.
- Choose I2C and select Yes to enable the ARM I2C interface.
- Select Ok and then Finish to exit the configuration menu.
- Reboot your Raspberry Pi 5 using sudo reboot for changes to take effect.

### Library installation for the OLED display.

#### Using pip (For other OS or virtual environments).
```
sudo pip3 install luma.oled
```

### Database

This project uses two MySQL tables. The installed database server is MariaDB Server version 11.8.9+ds-0+deb13u1.
The tables are:
- statusinfo – Stores CPU and hard disk temperature data.
- systemlog – Stores log entries and records events that occur within the project.
To create the tables, follow the instructions below.

```
create database serverstatus
use serverstatus;
create table statusinfo(
id int not null auto_increment,
cputemp decimal(3,1),
hdtemp decimal(3,1),

datecreated datetime default (current_timestamp),
primary key(id)
);

create table systemlog(
id int not null auto_increment,
logtext varchar(250),
infocode int,
datecreated datetime default (current_timestamp),
primary key(id)
);
```
A systemd service named temperaturestatus.service was created to automatically start the Python script whenever the file server is started, rebooted, or recovered from a shutdown.
```
Unit]
Description=Show temperature status.

[Service]
Type=simple
ExecStartPre=/bin/sleep 1
EnvironmentFile=/etc/filestorage/filestorage.conf
WorkingDirectory=/home/admin/servermonitor/
User=admin
ExecStart=/usr/bin/python3 /home/admin/servermonitor/status.py
Restart=on-abort

[Install]
WantedBy=multi-user.target
```
The MySQL password used by this project is stored in the etc/filestorage/filestorage.conf configuration file. Sensitive information, such as passwords, API keys, tokens, 
and database credentials, should never be stored directly in source code. A recommended approach is to use environment variables or the password can be stored in a conf file which is the method used in this project. 

## System management using C#

I have created a small C# file named systeminfo.cs that allows certain server management tasks to be controlled or executed remotely from a Visual Studio C# application.
The following tasks are supported:
- Restart the temperaturestatus.service.
- Reboot the server.
- Shut down the server.
- Retrieve system information.
- Check whether operating system updates are available.
- Install available operating system updates.
- Retrieve the server's IP address.

The systeminfo.cs file can be found in the System folder of this GitHub project.

### Installing .NET on the server

To use the C# file, you must first install .NET on the server by following these steps:
```
curl -sSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
bash dotnet-install.sh --channel LTS
echo 'export DOTNET_ROOT=$HOME/.dotnet' >> ~/.bashrc
echo 'export PATH=$PATH:$HOME/.dotnet' >> ~/.bashrc
source ~/.bashrc
```
### Configuring sudo permissions
To allow the application to manage system services without prompting for a sudo password, and to allow smartmontools to retrieve information about the NVMe drive, you must configure the appropriate sudo permissions.
Create a sudoers configuration file using:

```
sudo nano /etc/sudoers.d/servermonitor
```

Add the following lines to the bottom of the /etc/sudoers.d/servermonitor file after creating it.
```
admin ALL=(root) NOPASSWD: /usr/bin/systemctl restart temperaturestatus.service
admin ALL=(root) NOPASSWD: /usr/sbin/reboot
admin ALL=(root) NOPASSWD: /usr/sbin/shutdown now
admin ALL=(root) NOPASSWD: /usr/bin/apt-get update
admin ALL=(root) NOPASSWD: /usr/bin/apt-get full-upgrade -y
admin ALL=(root) NOPASSWD: /usr/sbin/smartctl -a /dev/nvme0n1
admin ALL=(root) NOPASSWD: /usr/sbin/smartctl -a /dev/sda
admin ALL=(root) NOPASSWD: /usr/bin/rsync
```
Security note: These rules grant passwordless execution of the specified commands. Make sure the C# file cannot be modified by unauthorized users. The second rule should also be reviewed to ensure it matches how the application is executed.

### Executing server management tasks

To execute different tasks defined in systeminfo.cs from the Visual Studio C# application, pass a number between 1 and 7 as a command-line argument.
Each number corresponds to a specific server management task.
For example, passing the number 5 instructs the application to check whether operating system updates are available.
The following C# code demonstrates how to execute this task remotely using SSH:

```
startInfo.FileName = "ssh.exe";
startInfo.Arguments = "admin@filestorage /home/admin/.dotnet/dotnet /home/admin/servermonitor/systeminfo.cs 5";
```
This command connects to the server using SSH and executes the C# file with the argument 5.
The application then checks whether operating system updates are available.

To manage storage and database backups, I created two small Bash scripts:

- backupstorage.sh – Manages backups of the file storage media.
- backupmysql.sh – Manages backups of the MariaDB database.

To automate the backup process, you can use the crontab command to schedule these scripts to run at specified times. <br />
```
crontab -e
```
Both Bash scripts can be found in the System folder of this GitHub project.

During the development of this project, I installed one external packages through the Visual Studio NuGet Package Manager
- MySql.Data (Oracle Corporation) The MySql.Data package, developed by Oracle Corporation, provides a .NET data provider for MySQL databases.
It enables the Visual Studio C# application to connect to a MySQL database, execute queries, retrieve data, and modify database records efficiently.

A picture of my project's Visual Studio application.

<img width="1527" height="841" alt="image" src="https://github.com/user-attachments/assets/643c1d98-a8fc-4588-ac88-35c3c1aa41a4" />




