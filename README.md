# Server Monitor


The purpose of this project was to build a file server for storing our files (documents, pictures, videos, project files, etc.) and to monitor the CPU and hard disk temperatures using a Visual Studio C# application.
The CPU and hard disk temperatures are read using a Python script. The same script also sends data to an OLED display and, through an MQTT service, to other devices on the same network. Additionally, 
it saves temperature data to a MySQL database every hour. The system stores temperature data for up to seven days, which can be viewed using the Visual Studio C# application.


The file server is a Raspberry Pi 5 running the Debian GNU/Linux 13 (Trixie) operating system.
I selected a Western Digital Blue SN5100 1 TB SSD for both the operating system and file storage. The Python script is located in the Python folder within this project. The installed Python version is 3.13.5.

To read the hard disk temperatures, you can install Smartmontools, for example.
```
sudo apt install smartmontools
```
To read the CPU temperature, use the data from the sys/class/thermal/thermal_zone0/tempcd wuth help of commando cat.

The following hardware components were used in this project:

- Raspberry Pi 5
- Raspberry Pi 5 case with an integrated M.2 board
- 1.3-inch OLED display
- NVMe M.2 SSD for operating system and file storage
  
### 1.3" oled display.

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

This project uses two MySQL database tables. The installed database server is MariaDB Server version 11.8.9+ds-0+deb13u1.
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

The MySQL password used by this project is stored in the etc/filestorage/filestorage.conf configuration file. Sensitive information, such as passwords, API keys, tokens, 
and database credentials, should never be stored directly in source code. A recommended approach is to use environment variables, which is the method used in this project. 

The .temperaturestatus 
service can also be controlled from the Visual Studio C# application. To allow the application to manage the service without prompting 
for a sudo password put this line at bottom of /etc/sudoers file with the help of sudo visudo.
```
%sudo   ALL=(ALL:ALL) ALL
```
I have created two small Bash scripts on the Raspberry Pi 5 device that check and update the fileserver., checkupdates.sh and updatesystem.sh. 
These scripts allow me to check for available updates and update the Raspberry Pi 5 device's operating system remotely from a Visual Studio C# application via an SSH connection. 
These two Bash scripts can be found in the System folder of this GitHub project.

- checkupdates.sh: This Bash script checks for available updates for the Raspberry Pi 5 operating system.
- updatesystem.sh: This Bash script installs all available updates on the Raspberry Pi 5 operating system.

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



