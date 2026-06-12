Imports Microsoft.VisualBasic.Devices
Imports System.Runtime.InteropServices
Imports System.Diagnostics

Public Class Form1
    Private movementEnabled As Boolean = True

    ' Global keyboard hook
    Private hookID As IntPtr = IntPtr.Zero
    Private hookProc As LowLevelKeyboardProc

    Private Const WH_KEYBOARD_LL As Integer = 13
    Private Const WM_KEYDOWN As Integer = &H100
    Private Const WM_SYSKEYDOWN As Integer = &H104

    Private Const VK_UP As Integer = &H26
    Private Const VK_DOWN As Integer = &H28
    Private Const VK_LEFT As Integer = &H25
    Private Const VK_RIGHT As Integer = &H27
    Private Const VK_ESCAPE As Integer = &H1B

    Private Delegate Function LowLevelKeyboardProc(ByVal nCode As Integer, ByVal wParam As IntPtr, ByVal lParam As IntPtr) As IntPtr

    <DllImport("user32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
    Private Shared Function SetWindowsHookEx(idHook As Integer, lpfn As LowLevelKeyboardProc, hMod As IntPtr, dwThreadId As UInteger) As IntPtr
    End Function

    <DllImport("user32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
    Private Shared Function UnhookWindowsHookEx(hhk As IntPtr) As Boolean
    End Function

    <DllImport("user32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
    Private Shared Function CallNextHookEx(hhk As IntPtr, nCode As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
    End Function

    <DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
    Private Shared Function GetModuleHandle(lpModuleName As String) As IntPtr
    End Function

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        Me.ActiveControl = Nothing
        ' Ensure the focus-reacquisition timer is stopped so the form does not steal focus
        Me.Timer1.Enabled = False
        Me.Timer1.Stop()
        ' Keep the form on top of other windows
        Me.TopMost = True
        UpdateTitle()

        ' Install global keyboard hook so arrow keys are handled even when unfocused
        hookProc = AddressOf LowLevelKeyboardProcImpl
        Dim hMod As IntPtr = GetModuleHandle(Process.GetCurrentProcess().MainModule.ModuleName)
        hookID = SetWindowsHookEx(WH_KEYBOARD_LL, hookProc, hMod, 0)
    End Sub
    Private Sub up_Click(sender As Object, e As EventArgs) Handles up.Click
        If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y - 10)
    End Sub

    Private Sub down_Click(sender As Object, e As EventArgs) Handles down.Click
        If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y + 10)
    End Sub

    Private Sub left_Click(sender As Object, e As EventArgs) Handles left.Click
        If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X - 10, Cursor.Position.Y)
    End Sub

    Private Sub right_Click(sender As Object, e As EventArgs) Handles right.Click
        If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X + 10, Cursor.Position.Y)
    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Up Then
            If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y - 10)
            e.SuppressKeyPress = True
            e.Handled = True
        ElseIf e.KeyCode = Keys.Down Then
            If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y + 10)
            e.SuppressKeyPress = True
            e.Handled = True
        ElseIf e.KeyCode = Keys.Left Then
            If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X - 10, Cursor.Position.Y)
            e.SuppressKeyPress = True
            e.Handled = True
        ElseIf e.KeyCode = Keys.Right Then
            If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X + 10, Cursor.Position.Y)
            e.SuppressKeyPress = True
            e.Handled = True
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ' Timer not used — no focus stealing. Kept for designer wiring.
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Up Then
            If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y - 10)
            Return True
        ElseIf keyData = Keys.Down Then
            If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y + 10)
            Return True
        ElseIf keyData = Keys.Left Then
            If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X - 10, Cursor.Position.Y)
            Return True
        ElseIf keyData = Keys.Right Then
            If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X + 10, Cursor.Position.Y)
            Return True
        End If


        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Function LowLevelKeyboardProcImpl(nCode As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
        Try
            If nCode >= 0 AndAlso (wParam.ToInt32() = WM_KEYDOWN OrElse wParam.ToInt32() = WM_SYSKEYDOWN) Then
                Dim vkCode As Integer = Marshal.ReadInt32(lParam)
                Select Case vkCode
                    Case VK_UP
                        If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y - 10)
                    Case VK_DOWN
                        If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y + 10)
                    Case VK_LEFT
                        If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X - 10, Cursor.Position.Y)
                    Case VK_RIGHT
                        If movementEnabled Then Cursor.Position = New Point(Cursor.Position.X + 10, Cursor.Position.Y)
                    Case VK_ESCAPE
                        movementEnabled = Not movementEnabled
                        UpdateTitle()
                End Select
            End If
        Catch
        End Try
        Return CallNextHookEx(hookID, nCode, wParam, lParam)
    End Function

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            If hookID <> IntPtr.Zero Then
                UnhookWindowsHookEx(hookID)
                hookID = IntPtr.Zero
            End If
        Catch
        End Try
    End Sub

    Private Sub UpdateTitle()
        If movementEnabled Then
            Me.Text = "MouseMover9000 - Movement: ON (Press Esc to toggle)"
        Else
            Me.Text = "MouseMover9000 - Movement: OFF (Press Esc to toggle)"
        End If
    End Sub
End Class
