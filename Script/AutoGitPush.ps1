# auto-git-push

$repoPath = "D:\otherwork\SomethingOrNothing\JiangNanXiDao2"
$logPath = "D:\otherwork\SomethingOrNothing\JiangNanXiDao2\Script\AutoGitPush.log"

Set-Location $repoPath
$time = Get-Date -Format "yyyy-MM--dd HH:mm:ss"
"[$time] 开始检查..." | Out-File -FilePath $logPath -Append -Encoding utf8NoBOM

$status = git status --porcelain
if($status){
    git add .
    $commitMsg = "自动提交 $time"
    git commit -m $commitMsg
    git push 

    if($LASTEXITCODE -eq 0){
        "[$time] commit and push successed: $commitmsg" | Out-File -FilePath $logPath -Append -Encoding utf8NoBOM
    }else{
        "[$time] check network" | Out-File -FilePath $logPath -Append -Encoding utf8NoBOM
    }
}else{
    "[$time] working area clear, do not need commit" | Out-File -FilePath $logPath -Append -Encoding utf8NoBOM
}