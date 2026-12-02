sourcefolder="/home/admin/storage/"
destfolder="/mnt/media/"

if mountpoint -q "/mnt/media"; then
    echo "Starting storage backup."
    mysql serverstatus -e 'insert into systemlogs (logtext, infocode) values ("Storage backup started", 0);'
    sudo rsync -a --no-owner --no-group --delete \
        "$sourcefolder" \
        "$destfolder" \
        --log-file="/home/admin/storage/System/logs/storagebackuplog_$(date '+%d-%m-%Y_%H_%M').log"
    echo "Storage backup completed."
    completeddate="storagebackuplog_$(date '+%d-%m-%Y_%H_%M').log"
    mysql serverstatus -e "insert into systemlogs (logtext, infocode) values ('Storage backup completed, check $completeddate', 0);"
else
    echo "Error: Backup media is not available."
    mysql serverstatus -e 'insert into systemlogs (logtext, infocode) values ("Storage backup failed", 1);'
    exit 1
fi
