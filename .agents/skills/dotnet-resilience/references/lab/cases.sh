set -euo pipefail
run(){ timeout 45 dotnet Recovery.dll "$@"; }
cut(){
  local status=0
  run "$1" || status=$?
  [[ $status == "$2" ]] || { echo "unexpected exit $status"; exit 1; }
  echo "expected process exit $status at $1"
}
cut before 81
cut after 82
run replay
cut delivered 83
run recover
cut unknown 85
run pending
cut compensated 84
run reconcile
