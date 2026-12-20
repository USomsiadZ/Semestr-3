#!/bin/bash
for _ in $(seq 1 120); do
  docker exec oracle-studia /opt/oracle/healthcheck.sh >/dev/null 2>&1 && exit 0
  sleep 2
done
exit 1
