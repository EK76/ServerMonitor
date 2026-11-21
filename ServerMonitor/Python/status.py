import subprocess
import re
import datetime
import time
import mysql.connector, sys
from mysql.connector import Error
from mysql.connector import errorcode

config = {
  'host':'localhost',
  'user':'adminuser',
  #'password':os.getenv("sqlpass"),
  'password':'Test0880!',
  'database':'serverstatus' 
}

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
    cputemp = round(cpustatus(), 1)
    hdtemp = round(hdstatus(), 1)
    print(f"CPU temp: {cputemp} | HD temp: {hdtemp}")
    connection = mysql.connector.connect(**config)
    cursor = connection.cursor()
    query = "insert into statusinfo(cputemp, hdtemp) VALUES (%s, %s)"
    cursor.execute(query, (cputemp, hdtemp))
    connection.commit()

lastrunhour = None
print("Temperature monitoring.")
while True:
  cpu = cpustatus()
  hd = hdstatus()
  now = datetime.datetime.now()
  if now.minute == 0 and now.hour != lastrunhour:
    addrecord()       
    lastrunhour = now.hour
  time.sleep(1)
