' dev_panel.vbs - start the GeneCultivation dev panel (ASCII only: avoids WSH encoding issues)
Option Explicit
Dim fso, shell, here, scriptPath, logFile, py, cmd, logText, ts
Set fso = CreateObject("Scripting.FileSystemObject")
Set shell = CreateObject("WScript.Shell")

here = fso.GetParentFolderName(WScript.ScriptFullName)
scriptPath = fso.BuildPath(here, "dev_panel.py")
logFile = fso.BuildPath(here, "dev_panel_" & Stamp() & ".log")

If Not fso.FileExists(scriptPath) Then
    MsgBox "dev_panel.py not found:" & vbCrLf & scriptPath, 16, "GeneCultivation dev panel"
    WScript.Quit 1
End If

py = ""
If FindExe("py.exe") Then
    py = "py -3"
ElseIf FindExe("python.exe") Then
    py = "python"
ElseIf FindExe("python3.exe") Then
    py = "python3"
End If

If py = "" Then
    MsgBox "Python 3 not found (py / python / python3). Install Python 3 and add it to PATH.", 16, "GeneCultivation dev panel"
    WScript.Quit 1
End If


shell.CurrentDirectory = here
cmd = "cmd /c " & py & " """ & scriptPath & """ > """ & logFile & """ 2>&1"
shell.Run cmd, 0, False
WScript.Sleep 2500

logText = ""
If fso.FileExists(logFile) Then
    Set ts = fso.OpenTextFile(logFile, 1, False)
    If Not ts.AtEndOfStream Then logText = ts.ReadAll()
    ts.Close
End If

If InStr(logText, "Traceback") > 0 Or InStr(logText, "OSError") > 0 Then
    MsgBox "Dev panel failed to start. See log:" & vbCrLf & logFile, 16, "GeneCultivation dev panel"
    shell.Run "notepad.exe """ & logFile & """", 1, False
End If

Function Stamp()
    Dim d
    d = Now
    Stamp = Right("0000" & Year(d), 4) & Right("00" & Month(d), 2) & Right("00" & Day(d), 2) & "_" & Right("00" & Hour(d), 2) & Right("00" & Minute(d), 2) & Right("00" & Second(d), 2)
End Function

Function FindExe(name)
    Dim p, dirs, d
    FindExe = False
    On Error Resume Next
    p = shell.ExpandEnvironmentStrings("%PATH%")
    dirs = Split(p, ";")
    For Each d In dirs
        If Len(d) > 0 Then
            If fso.FileExists(fso.BuildPath(d, name)) Then
                FindExe = True
                Exit Function
            End If
        End If
    Next
    On Error GoTo 0
End Function
