showdate=$(date +"%d-%m-%Y_%H:%M")
if mysqldump -u adminuser serverstatus > /home/admin/storage/System/backup/backupdb_${showdate}.sql
then
  echo "Backup ok."
  completeddate="backupdb_$(date '+%d-%m-%Y_%H_%M').sql"
  mysql serverstatus -e "insert into systemlogs (logtext, infocode) values ('Database backup completed, check $completeddate', 0);"
else
 echo $showdate " Backup failed."
 echo $showdate " Datebase failed." >> /home/admin/storage/System/logs/database.txt
fi
