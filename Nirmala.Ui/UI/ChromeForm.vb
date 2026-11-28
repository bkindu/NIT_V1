Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

''' <summary>Borderless window with a custom title bar, drag, resize, and taskbar-aware maximise.</summary>
Public Class ChromeForm
    Inherits Form

    Private Const WmNcHitTest As Integer = &H84
    Private Const WmGetMinMaxInfo As Integer = &H24
    Private Const HtClient As Integer = 1
    Private Const HtCaption As Integer = 2
    Private Const HtLeft As Integer = 10
    Private Const HtRight As Integer = 11
    Private Const HtTop As Integer = 12
    Private Const HtTopLeft As Integer = 13
    Private Const HtTopRight As Integer = 14
    Private Const HtBottom As Integer = 15
    Private Const HtBottomLeft As Integer = 16
    Private Const HtBottomRight As Integer = 17

    Private ReadOnly _title As New AppTitleBar()
    Private ReadOnly _content As New Panel()
    Private _customChrome As Boolean

    ''' <summary>Creates a light, borderless window.</summary>
    Public Sub New()
        AutoScaleMode = AutoScaleMode.Dpi
        Font = Theme.Body
        BackColor = Theme.Window
        ForeColor = Theme.TextPrimary
        FormBorderStyle = FormBorderStyle.None
        StartPosition = FormStartPosition.CenterScreen
        MinimumSize = New Size(Theme.MinimumWindowWidth, Theme.MinimumWindowHeight)
        DoubleBuffered = True
        Dim mark = BrandAssets.AppIcon()
        If mark IsNot Nothing Then Icon = mark
        _title.Dock = DockStyle.None
        _content.Dock = DockStyle.None
        _content.BackColor = Theme.Window
        Controls.Add(_content)
        Controls.Add(_title)
        AddHandler Resize, Sub() PlaceDefaultChrome()
        PlaceDefaultChrome()
        AddHandler _title.MinimizeClicked, Sub() WindowState = FormWindowState.Minimized
        AddHandler _title.MaximizeClicked, AddressOf ToggleMaximise
        AddHandler _title.CloseClicked, Sub() Close()
        AddHandler _title.CaptionDoubleClick, AddressOf ToggleMaximise
        AddHandler SizeChanged, Sub() _title.Maximised = (WindowState = FormWindowState.Maximized)
    End Sub

    ''' <summary>Blue title strip.</summary>
    Public ReadOnly Property TitleBar As AppTitleBar
        Get
            Return _title
        End Get
    End Property

    ''' <summary>The shell places its own title, menu, and status. This window then leaves them alone.</summary>
    Protected Sub UseCustomChrome()
        _customChrome = True
    End Sub

    ''' <summary>Area under the title bar. Dock child views here.</summary>
    Public ReadOnly Property ContentHost As Panel
        Get
            Return _content
        End Get
    End Property

    ''' <summary>Text shown in the blue title bar.</summary>
    Public Property Caption As String
        Get
            Return _title.Caption
        End Get
        Set(value As String)
            _title.Caption = value
            Text = value
        End Set
    End Property

    Private Sub PlaceDefaultChrome()
        If _customChrome Then Return
        Dim top = Math.Max(_title.Height, Theme.Px(Me, Theme.TitleBarHeight))
        _title.SetBounds(0, 0, ClientSize.Width, top)
        _content.SetBounds(0, top, ClientSize.Width, Math.Max(0, ClientSize.Height - top))
        _title.BringToFront()
    End Sub

    Private Sub ToggleMaximise(sender As Object, e As EventArgs)
        If WindowState = FormWindowState.Maximized Then
            WindowState = FormWindowState.Normal
        Else
            WindowState = FormWindowState.Maximized
        End If
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = WmGetMinMaxInfo Then
            ApplyWorkArea(m)
            Return
        End If
        If m.Msg = WmNcHitTest AndAlso WindowState <> FormWindowState.Maximized Then
            Dim hit = HitTest(PointToClient(Cursor.Position))
            If hit <> HtClient Then
                m.Result = New IntPtr(hit)
                Return
            End If
        End If
        MyBase.WndProc(m)
    End Sub

    Private Function HitTest(local As Point) As Integer
        Dim grip = Theme.Px(Me, Theme.ResizeGrip)
        Dim left = local.X <= grip
        Dim right = local.X >= ClientSize.Width - grip
        Dim top = local.Y <= grip
        Dim bottom = local.Y >= ClientSize.Height - grip
        If top AndAlso left Then Return HtTopLeft
        If top AndAlso right Then Return HtTopRight
        If bottom AndAlso left Then Return HtBottomLeft
        If bottom AndAlso right Then Return HtBottomRight
        If left Then Return HtLeft
        If right Then Return HtRight
        If top Then Return HtTop
        If bottom Then Return HtBottom
        If _title.Bounds.Contains(local) AndAlso _title.DraggableAt(_title.PointToClient(PointToScreen(local))) Then
            Return HtCaption
        End If
        Return HtClient
    End Function

    Private Sub ApplyWorkArea(ByRef m As Message)
        MyBase.WndProc(m)
        Dim info = Marshal.PtrToStructure(Of MinMaxInfo)(m.LParam)
        Dim monitor = Screen.FromHandle(Handle)
        Dim work = monitor.WorkingArea
        Dim bounds = monitor.Bounds
        info.MaxPosition.X = work.Left - bounds.Left
        info.MaxPosition.Y = work.Top - bounds.Top
        info.MaxSize.X = work.Width
        info.MaxSize.Y = work.Height
        info.MinTrackSize.X = MinimumSize.Width
        info.MinTrackSize.Y = MinimumSize.Height
        Marshal.StructureToPtr(info, m.LParam, False)
    End Sub

    <StructLayout(LayoutKind.Sequential)>
    Private Structure MinMaxPoint
        Public X As Integer
        Public Y As Integer
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Private Structure MinMaxInfo
        Public Reserved As MinMaxPoint
        Public MaxSize As MinMaxPoint
        Public MaxPosition As MinMaxPoint
        Public MinTrackSize As MinMaxPoint
        Public MaxTrackSize As MinMaxPoint
    End Structure
End Class
