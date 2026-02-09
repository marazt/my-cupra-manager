## DB Connection

```bash
aws --profile marazt-060795940556 ssm start-session --target i-02881146b0a6fee5f --document-name AWS-StartPortForwardingSessionToRemoteHost --parameters '{"portNumber":["5432"],"localPortNumber":["5432"],"host":["prd-my-cupra-manager-rds-euw1.cf2ssycsorhe.eu-west-1.rds.amazonaws.com"]}'
```

```bash
ssh -i mcm -L 5431:localhost:5432 ubuntu@54.220.239.226 
ssh -i mcm2 -L 5431:localhost:5432 -L 9001:localhost:9001 ubuntu@54.220.239.226
```

## Docker Build

```bash
aws ecr get-login-password --profile marazt-060795940556 | docker login --username AWS --password-stdin 060795940556.dkr.ecr.eu-west-1.amazonaws.com
```

```bash
docker build -f Dockerfile.app -t 060795940556.dkr.ecr.eu-west-1.amazonaws.com/prd-my-cupra-manager-app-euw1:1.0.14 --platform linux/amd64
```

```bash
docker push 060795940556.dkr.ecr.eu-west-1.amazonaws.com/prd-my-cupra-manager-app-euw1:1.0.14
```

## Backup DB

```bash
/bin/bash /Users/marekpolak/Projects/private/my-cupra-manager/MyCupraManager/Infrastructure/scripts/backup_and_copy_db_to_localhost.sh
```

# Auth Issues

https://github.com/daernsinstantfortress/cupra_we_connect?tab=readme-ov-file
