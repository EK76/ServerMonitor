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

config = {
  'host':'localhost',
  'user':'adminuser',
  'password':os.getenv("sqlpass"),
  'database':'serverstatus' 
}

broker = "192.168.0.153"   # MQTT broker IP
topic = "tempdata"

client = mqtt.Client(mqtt.CallbackAPIVersion.VERSION2)
client.connect(broker, 1883, 60)


def cpustatus():
    with open("/sys/class/thermal/thermal_zone0/temp") as f:
        return float(f.read()) / 1000.0

def hdstatus():
    result = subprocess.run(
        ["sudo","smartctl", "-a", "/dev/nvme0n1"],
        capture_output=True,
        text=True
    )

    match = re.search(r"Temperature:\s+(\d+)", result.stdout)
    if match:
        return int(match.group(1))
    return None

def addrecord():
 #   cputemp = round(cpustatus(), 1)
 #   hdtemp = round(hdstatus(), 1)
    print(f"CPU temp: {cputemp} | HD temp: {hdtemp}")
    connection = mysql.connector.connect(**config)
    cursor = connection.cursor()
    query = "insert into statusinfo(cputemp, hdtemp) VALUES (%s, %s)"
    cursor.execute(query, (cputemp, hdtemp))
    connection.commit()

def oledinfo(row1, row2, row3, row4):
  row4 = now.strftime("%d-%m-%Y  %H:%M")
  with canvas(device) as draw:
    draw.rectangle(device.bounding_box, outline="white", fill="black")
    draw.text((5, 10), row1, fill="white")
    draw.text((5, 22), row2, fill="white")
    draw.text((5, 34), row3, fill="white")
    draw.text((5, 46), row4, fill="white")

serial = i2c(port=1, address=0x3C)
device = sh1106(serial, width=128, height=64, rotate=2)
lastrunhour = None
count = 0
print("Temperature monitoring.")
while True:
  cputemp = round(cpustatus(),0)
  hdtemp = round(hdstatus(),0)
  now = datetime.datetime.now()
  if now.minute == 0 and now.hour != lastrunhour:
    addrecord()       
    lastrunhour = now.hour  
  if count == 10:
    payload = {
      "CPU temp": cputemp,
      "HD temp": hdtemp
    }
    showdate = now.strftime("%d-%m-%Y %H:%M")
    client.publish(topic, f"Date:{showdate} CPU temp:{cputemp} °C HD temp:{hdtemp} °C")

    oledinfo(f"CPU temp: {cputemp}", f"HD temp: {hdtemp}","","")
    #client.publish(topic, json.dumps(payload))
    print(f"Count: {count}")
    count = 0
  time.sleep(1)
  count = count + 1
