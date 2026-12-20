#!/bin/bash
set -e
cd "$(dirname "$0")"
docker create --name oracle-studia --restart no \
  -p 127.0.0.1:15210:1521 \
  -e ORACLE_PASSWORD=admin -e APP_USER=student -e APP_USER_PASSWORD=student \
  -v "$PWD:/makieta:ro" \
  -v "$PWD/init:/container-entrypoint-initdb.d:ro" \
  -v oracle-studia-data:/opt/oracle/oradata \
  gvenzl/oracle-free:23-slim-faststart
systemctl --user link "$PWD"/systemd/*.service "$PWD"/systemd/*.socket "$PWD"/systemd/*.timer
systemctl --user enable --now oracle-studia.socket oracle-studia-bezczynnosc.timer
