import subprocess
import re
import datetime
import time
import mysql.connector, sys
from mysql.connector import Error
from mysql.connector import errorcode
from luma.core.interface.serial import i2c
from luma.core.render import canvas
from luma.oled.device import sh1106
import paho.mqtt.client as mqtt
import json
import os 
import signal


config = {
  'host':'localhost',
  'user':'adminuser',
  'password':os.getenv("sqlpass"),
  'database':'serverstatus' 
}

broker = "Filestorage"  
topic = "tempdata"

client = mqtt.Client(mqtt.CallbackAPIVersion.VERSION2)
client.connect(broker, 1883, 60)

def cpustatus():
    with open("/sys/class/thermal/thermal_zone0/temp") as f:
        return float(f.read()) / 1000.0

def hdstatus():
    result = subprocess.run(
        ["sudo", "-n", "/usr/sbin/smartctl", "-a", "/dev/nvme0n1"],
        capture_output=True,
        text=True
    )

    if result.stderr:
        print(f"smartctl message: {result.stderr.strip()}")
    match = re.search(r"Temperature:\s+(\d+)", result.stdout)

    if match:
        return int(match.group(1))
    print("Error: Could not read NVMe temperature")
    return None

def addrecord(checkdb):
    checkdb = True
    print(f"CPU temp: {cputemp} | HD temp: {hdtemp}")
    try:  
      connection = mysql.connector.connect(**config)
      cursor = connection.cursor()
      query = "insert into statusinfo(cputemp, hdtemp) VALUES (%s, %s)"
      cursor.execute(query, (cputemp, hdtemp))
      connection.commit()

      query = "delete from statusinfo where id not in (select id from(select id from statusinfo order by id desc limit 168 )info)"
      cursor.execute(query)
      connection.commit()

      connection.close()
    except mysql.connector.Error as e:
      checkdb = False
      print(f"MySQL error: {e}")
    return checkdb

def oledinfo(row1, row2, row3, row4):
  row1 = now.strftime("%d-%m-%Y  %H:%M")
  with canvas(device) as draw:
    draw.rectangle(device.bounding_box, outline="white", fill="black")
    draw.text((5, 10), row1, fill="white")
    draw.text((5, 22), row2, fill="white")
    draw.text((5, 34), row3, fill="white")
    draw.text((5, 46), row4, fill="white")

def cleanup(signum, frame):
  print("Closing program and cleaning up resources.")
  try:
    device.cleanup()
  except Exception as e:
    print(e)
    sys.exit(0)

signal.signal(signal.SIGTERM, cleanup)
signal.signal(signal.SIGINT, cleanup)
try:
  serial = i2c(port=1, address=0x3C)
  device = sh1106(serial, width=128, height=64, rotate=2)
  lastrunhour = None
  count = 0
  checkdb = True
  print("Temperature monitoring.")
  while True:
    cputemp = round(cpustatus(),1)
    hdtemp = round(hdstatus(),1)
    now = datetime.datetime.now()
    if now.minute == 0 and now.hour != lastrunhour:
      checkdb = addrecord(checkdb)       
      lastrunhour = now.hour  
     
    if count == 10:
      payload = {
        "CPU temp": cputemp,
        "HD temp": hdtemp
      }
      showdate = now.strftime("%d-%m-%Y %H:%M")
      if checkdb == True:
        client.publish(topic, f"{showdate} CPU temp: {cputemp} °C | HD temp: {hdtemp} °C")
        oledinfo(f"",f"CPU temp: {cputemp} C",f"HD temp: {hdtemp} C",f"")
        print(f"Count: {count}")
      else:
        client.publish(topic, f"Read error temperature data")
        oledinfo(f"",f"CPU temp: {cputemp} C",f"HD temp: {hdtemp} C",f"Database error")
        print(f"Count: {count}")
      count = 0
    time.sleep(1)
    count = count + 1
except KeyboardInterrupt:
    print("Exit!")  
