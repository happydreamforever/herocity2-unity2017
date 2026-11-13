@echo off
set src=%~dp0HeroCityAsset
set dest=%~dp0StreamingAssets
echo 生成RVL并加密文件名
echo %src% 
echo %dest%
RVLGenerator %src% %dest%
pause