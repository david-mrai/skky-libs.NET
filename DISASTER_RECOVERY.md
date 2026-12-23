# Disaster Recovery Guide

## Overview

Disaster recovery planning and procedures for business continuity.

## Recovery Point Objective (RPO)

Target data loss tolerance:
- **Critical Systems**: 15 minutes (every 15 min backup)
- **Important Systems**: 1 hour (hourly backup)
- **Standard Systems**: 4 hours (4x daily backup)
- **Non-Critical**: Daily backup

## Recovery Time Objective (RTO)

Target recovery time:
- **Critical Systems**: < 1 hour
- **Important Systems**: < 4 hours
- **Standard Systems**: < 24 hours
- **Non-Critical**: Best effort

## Backup Strategy

### Database Backups

**Full Backup**
```sql
-- Full backup (daily)
BACKUP DATABASE SkkyDB 
TO DISK = 'D:\Backups\SkkyDB_Full_2026_12_23.bak'
WITH COMPRESSION

-- Verify backup
RESTORE VERIFYONLY 
FROM DISK = 'D:\Backups\SkkyDB_Full_2026_12_23.bak'
```

**Incremental Backup**
```sql
-- Incremental backup (every 4 hours)
BACKUP DATABASE SkkyDB 
TO DISK = 'D:\Backups\SkkyDB_Incr_2026_12_23_12.bak'
WITH DIFFERENTIAL, COMPRESSION

-- Transaction log backup (every 15 minutes)
BACKUP LOG SkkyDB
TO DISK = 'D:\Backups\SkkyDB_Log_2026_12_23_1200.bak'
WITH COMPRESSION
```

**Backup Schedule**
```
Monday:    Full backup (21:00)
Tue-Sun:   Incremental backup (21:00)
Every 4h:  Transaction log backup
Every 15m: Transaction log backup (critical)
```

### Application Backups

```bash
# Backup application files
7z a -r -mx9 app_backup_2026_12_23.7z \\app-server\release\

# Backup configuration
copy app.config backup\app_2026_12_23.config

# Backup binaries
7z a binaries_backup_2026_12_23.7z bin\Release\*.dll
```

### Cloud Backups

**Azure Backup**
```powershell
# Configure backup vault
$vault = Get-AzRecoveryServicesVault -ResourceGroupName "MyRG"
Set-AzRecoveryServicesBackupProperties -Vault $vault

# Enable backup
Enable-AzRecoveryServicesBackupProtection `
  -PolicyName "MyPolicy" `
  -VM "MyVM"

# Trigger backup
Backup-AzRecoveryServicesBackupItem `
  -Item $backupItem
```

## Disaster Recovery Plan

### Disaster Levels

**Level 1: Minor Outage (< 1 hour)**
- Database connectivity issue
- Single server failure
- Network blip

Response: Failover to standby, automatic recovery

**Level 2: Partial Outage (1-4 hours)**
- Regional failure
- Multiple server failure
- Database corruption (partial)

Response: Failover to backup region, restore from backup

**Level 3: Total Outage (> 4 hours)**
- Data center failure
- Ransomware attack
- Complete infrastructure failure

Response: Full disaster recovery activation

### DR Activation Checklist

**Activation Phase**
- [ ] Assess disaster scope
- [ ] Notify stakeholders
- [ ] Activate DR team
- [ ] Declare DR status
- [ ] Begin DR procedures

**Recovery Phase**
- [ ] Restore from backup
- [ ] Failover to DR environment
- [ ] Verify data integrity
- [ ] Validate application
- [ ] Restore to operational state

**Validation Phase**
- [ ] Verify all systems operational
- [ ] Check data consistency
- [ ] Run health checks
- [ ] Load test
- [ ] User acceptance testing

**Transition Phase**
- [ ] Switch production traffic
- [ ] Monitor for issues
- [ ] Update DNS if needed
- [ ] Communicate status
- [ ] Close DR ticket

## Failover Procedures

### Automatic Failover

```csharp
public class AutomaticFailover
{
    private readonly HealthCheck healthCheck;
    private readonly FailoverManager failoverManager;
    
    public void MonitorAndFailover()
    {
        while (true)
        {
            if (!healthCheck.IsHealthy())
            {
                logger.Error("Primary system unhealthy - initiating failover");
                failoverManager.FailoverToSecondary();
                NotifyOps("Failover completed to secondary");
            }
            
            Thread.Sleep(TimeSpan.FromSeconds(30));
        }
    }
}
```

### Manual Failover

```bash
# 1. Assess situation
ping primary-server
# No response - proceed with failover

# 2. Notify team
pagerduty trigger "Primary database down"

# 3. Update DNS to point to secondary
aws route53 change-resource-record-sets \
  --hosted-zone-id Z123ABC \
  --change-batch file://failover.json

# 4. Verify traffic routed to secondary
curl https://api.example.com/health

# 5. Monitor secondary
watch -n 1 'curl https://api.example.com/metrics'

# 6. Restore primary when available
# ... run restoration procedures
```

## Testing DR

### DR Drill Schedule
```
Quarterly: Full DR drill (simulate total outage)
Monthly: Failover test (test failover capability)
Weekly: Backup verification (verify backups are valid)
```

### DR Drill Procedure

```
1. Schedule drill (announce maintenance window)
2. Create isolated test environment
3. Restore from backup to test environment
4. Validate all systems functional
5. Run smoke tests
6. Document any issues
7. Destroy test environment
8. Report results to stakeholders
```

## Data Retention

### Backup Retention Policy
```
Daily backup:      Keep 7 copies (1 week)
Weekly backup:     Keep 4 copies (1 month)
Monthly backup:    Keep 12 copies (1 year)
Yearly backup:     Keep 7 copies (7 years)
```

### Archive Strategy
```
< 1 month old:     Hot storage (immediate restore)
1-12 months old:   Warm storage (< 1 hour restore)
> 1 year old:      Cold storage (< 24 hour restore)
```

## Recovery Procedures

### Database Recovery

```sql
-- Restore from full backup
RESTORE DATABASE SkkyDB 
FROM DISK = 'D:\Backups\SkkyDB_Full_2026_12_23.bak'
WITH NORECOVERY

-- Restore incremental backups in order
RESTORE DATABASE SkkyDB
FROM DISK = 'D:\Backups\SkkyDB_Incr_2026_12_23.bak'
WITH NORECOVERY

-- Restore transaction logs
RESTORE LOG SkkyDB
FROM DISK = 'D:\Backups\SkkyDB_Log_2026_12_23.bak'
WITH RECOVERY

-- Verify recovery
DBCC CHECKDB (SkkyDB)
```

### Application Recovery

```bash
# 1. Stop current application
stop-service MyApp

# 2. Restore binaries
Remove-Item C:\App\bin\* -Force
7z x app_backup.7z -oC:\App

# 3. Restore configuration
Copy-Item backup\app.config C:\App\app.config

# 4. Restart application
start-service MyApp

# 5. Verify health
curl https://localhost/api/health
```

## RTO/RPO Verification

### Verify RPO
```bash
# Check latest backup
Get-ChildItem D:\Backups\ | Sort-Object LastWriteTime -Descending | Select-Object -First 1

# If older than RPO threshold, trigger backup
if ((Get-Date) - $lastBackup.LastWriteTime -gt $rpo) {
    Start-Backup
}
```

### Verify RTO
```bash
# 1. Record start time
$startTime = Get-Date

# 2. Restore from backup
Restore-Database

# 3. Record end time
$endTime = Get-Date
$duration = $endTime - $startTime

# 4. Verify within RTO
if ($duration -gt $rto) {
    Write-Error "RTO exceeded: $duration > $rto"
}
```

## Communication Plan

### Internal Communication
```
Incident declared
  → Every 15 minutes: Status update
  → Escalation if no progress within 1 hour
  → Recovery started: "In recovery phase"
  → Testing phase: "In testing phase"
  → Ready for production: "Preparing to return to production"
  → Returned: "Service restored"
```

### External Communication
```
"We experienced a service disruption. Our team is investigating.
We will update you every 30 minutes with status.
Thank you for your patience."

After recovery:
"Service has been restored. We apologize for the disruption.
A full incident report will be available within 48 hours."
```

---

**Last Updated**: 2026-12-23
