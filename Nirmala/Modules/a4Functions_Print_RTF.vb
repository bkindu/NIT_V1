Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Runtime.InteropServices
Imports Nirmala.Ui

' VB6: a4Functions_Print_RTF. RTF print, paper print, and number formatting.

Public Module a4Functions_Print_RTF
    Private iPos As Integer
    Private sSign As String
    Private Const EM_FORMATRANGE As Integer = &H439
    Private Const LOGPIXELSX As Integer = 88
    Private Const LOGPIXELSY As Integer = 90
    Private Const PHYSICALOFFSETX As Integer = 112
    Private Const PHYSICALOFFSETY As Integer = 113

    <StructLayout(LayoutKind.Sequential)>
    Private Structure RECT
        Public Left As Integer
        Public Top As Integer
        Public Right As Integer
        Public Bottom As Integer
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Private Structure CHARRANGE
        Public cpMin As Integer
        Public cpMax As Integer
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Private Structure FORMATRANGE
        Public hdc As IntPtr
        Public hdcTarget As IntPtr
        Public rc As RECT
        Public rcPage As RECT
        Public chrg As CHARRANGE
    End Structure

    <DllImport("gdi32.dll")>
    Private Function GetDeviceCaps(hdc As IntPtr, nIndex As Integer) As Integer
    End Function

    <DllImport("user32.dll", EntryPoint:="SendMessageW")>
    Private Function SendMessageFormat(hWnd As IntPtr, msg As Integer, wParam As IntPtr, ByRef lParam As FORMATRANGE) As IntPtr
    End Function

    <DllImport("user32.dll", EntryPoint:="SendMessageW")>
    Private Function SendMessageFree(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
    End Function

    Private Class PaperPage
        Public FontSize As Single
        Public Lines As List(Of String)
    End Class

    ' VB6: Format_RA. Decimal number to hh:mm text. Zero returns " 0:00".
    Public Function Format_RA(ByVal dX As Double) As String
        Dim sText As String = ""
        Dim sTxt As String
        If dX < 0 Then sText = "-"
        dX = Math.Abs(dX)
        If dX = 0 Then
            Format_RA = " 0:00"
            Exit Function
        End If
        sTxt = "00" & Trim(Str(dX))
        If InStr(sTxt, ".") = 0 Then sTxt = sTxt & ".00"
        iPos = InStr(sTxt, ".")
        Format_RA = sText & Mid(sTxt, iPos - 2, 2) & ":" & Mid(sTxt, iPos + 1, 2)
    End Function

    ' VB6: RAKV. Rasi:ansh:kala:vikala text. Writes global iLen.
    Public Function RAKV(ByVal dX As Double) As String
        If dX = 0 Then
            RAKV = " 0:00:00:00"
            Exit Function
        End If
        sTxt = "00" & Trim(Str(Format(dX, "00.000000"))) & "00.000000"
        iLen = InStr(sTxt, ".")
        RAKV = Mid(sTxt, iLen - 2, 2) & ":" _
                    & Mid(sTxt, iLen + 1, 2) _
                    & ":" & Mid(sTxt, iLen + 3, 2) _
                    & ":" & Mid(sTxt, iLen + 5, 2)
    End Function

    ' VB6: Format_RAKV. Rasi:ansh:kala:vikala text. Zero returns " 0:00:00:00".
    Public Function Format_RAKV(ByVal dX As Double) As String
        If dX = 0 Then
            Format_RAKV = " 0:00:00:00"
            Exit Function
        End If
        Dim sTxt = "00" & Trim(Str(Format(dX, "00.000000"))) & "00.000000"
        iPos = InStr(sTxt, ".")
        Format_RAKV = Mid(sTxt, iPos - 2, 2) & ":" _
                    & Mid(sTxt, iPos + 1, 2) _
                    & ":" & Mid(sTxt, iPos + 3, 2) _
                    & ":" & Mid(sTxt, iPos + 5, 2)
    End Function

    ' VB6: tt. Appends one line to the global reading buffer Tx.
    Public Sub tt(ByVal Txt As String)
        Tx = Tx & Chr(13) & Txt
    End Sub

    ' VB6: Print #1, Tx. Windows-1252, CR inside Tx, CR+LF after the buffer.
    Public Sub WriteTextGanit(body As String)
        Using writer As New System.IO.StreamWriter(".\Text_Ganit.Txt", False, System.Text.Encoding.GetEncoding(1252))
            writer.NewLine = vbCrLf
            If body IsNot Nothing Then writer.Write(body)
            writer.WriteLine()
        End Using
    End Sub

    ' VB6: PrintRTFWithMargins. Prints the rich text with inch margins.
    Public Function PrintRTFWithMargins(RTFControl As RichTextBox, ByVal LeftMargin As Single, ByVal TopMargin As Single, ByVal RightMargin As Single, ByVal BottomMargin As Single) As Boolean
        PrintRTFWithMargins = PrintRtfCore(RTFControl, 0, -1, LeftMargin, TopMargin, RightMargin, BottomMargin)
    End Function

    ' VB6: RichTextBox.SelPrint. Prints the current selection.
    Public Sub SelPrint(RTFControl As RichTextBox)
        If RTFControl.SelectionLength <= 0 Then Exit Sub
        PrintRtfCore(RTFControl, RTFControl.SelectionStart, RTFControl.SelectionStart + RTFControl.SelectionLength, 1, 1, 1, 1)
    End Sub

    Private Function PrintRtfCore(RTFControl As RichTextBox, cpMin As Integer, cpMax As Integer, LeftMargin As Single, TopMargin As Single, RightMargin As Single, BottomMargin As Single) As Boolean
        Dim doc As New PrintDocument()
        Dim cp As Integer = cpMin
        Dim limit As Integer = cpMax
        If limit < 0 OrElse limit > RTFControl.TextLength Then limit = RTFControl.TextLength
        AddHandler doc.PrintPage,
            Sub(sender, e)
                Dim hdc = e.Graphics.GetHdc()
                Try
                    Dim dpiX = GetDeviceCaps(hdc, LOGPIXELSX)
                    Dim dpiY = GetDeviceCaps(hdc, LOGPIXELSY)
                    If dpiX <= 0 Then dpiX = 300
                    If dpiY <= 0 Then dpiY = 300
                    Dim offX = CInt(GetDeviceCaps(hdc, PHYSICALOFFSETX) * 1440.0 / dpiX)
                    Dim offY = CInt(GetDeviceCaps(hdc, PHYSICALOFFSETY) * 1440.0 / dpiY)
                    Dim pageW = CInt(e.PageBounds.Width * 14.4)
                    Dim pageH = CInt(e.PageBounds.Height * 14.4)
                    Dim fmt As FORMATRANGE
                    fmt.hdc = hdc
                    fmt.hdcTarget = hdc
                    fmt.rcPage.Right = pageW
                    fmt.rcPage.Bottom = pageH
                    fmt.rc.Left = CInt(LeftMargin * 1440) - offX
                    fmt.rc.Top = CInt(TopMargin * 1440) - offY
                    fmt.rc.Right = (pageW - CInt(RightMargin * 1440)) - offX
                    fmt.rc.Bottom = (pageH - CInt(BottomMargin * 1440)) - offY
                    fmt.chrg.cpMin = cp
                    fmt.chrg.cpMax = cpMax
                    Dim pos = CInt(SendMessageFormat(RTFControl.Handle, EM_FORMATRANGE, New IntPtr(1), fmt))
                    If pos <= cp Then
                        e.HasMorePages = False
                    Else
                        cp = pos
                        e.HasMorePages = cp < limit
                    End If
                Finally
                    e.Graphics.ReleaseHdc(hdc)
                End Try
            End Sub
        Try
            doc.Print()
            PrintRtfCore = True
        Finally
            SendMessageFree(RTFControl.Handle, EM_FORMATRANGE, IntPtr.Zero, IntPtr.Zero)
        End Try
    End Function

    ' VB6: Print_Horoscope_on_Paper. Prints Text_Ganit.Txt, page by page.
    Public Sub Print_Horoscope_on_Paper()
        Dim iPageNum As Integer
        Dim iLastPage As Integer
        Dim iPgNum_BegNarrowFont As Integer
        Dim iPgNum_EndNarrowFont As Integer
        iLM = 5
        If sChoice = "DETAILED" Then
            iLastPage = 30
            iPgNum_BegNarrowFont = 14
            iPgNum_EndNarrowFont = 16
        ElseIf sChoice = "MEDIUM" Then
            iLastPage = 20
            iPgNum_BegNarrowFont = 9
            iPgNum_EndNarrowFont = 10
        End If

        Dim fontSize As Single = 9
        Dim pages As New List(Of PaperPage)
        Dim lines As New List(Of String)
        SafeFileClose(1)
        FileOpen(1, ".\Text_Ganit.Txt", OpenMode.Input)
        Try
            Do While Not EOF(1)
                sTxt = LineInput(1)
                If InStr(sTxt, "Page No. :") > 0 Then
                    lines.Add(Tabbed(sTxt))
                    pages.Add(New PaperPage With {.FontSize = fontSize, .Lines = lines})
                    lines = New List(Of String)
                    iPageNum = CInt(Mid(sTxt, InStr(sTxt, ":") + 1))
                    If iPageNum = iLastPage Then Exit Do
                    If iPageNum >= iPgNum_BegNarrowFont AndAlso iPageNum <= iPgNum_EndNarrowFont Then
                        fontSize = 6.5F
                    Else
                        fontSize = 9
                    End If
                Else
                    If iPageNum >= iPgNum_BegNarrowFont AndAlso iPageNum <= iPgNum_EndNarrowFont Then sTxt = Space(iLM) & sTxt
                    lines.Add(Tabbed(sTxt))
                End If
            Loop
        Finally
            SafeFileClose(1)
        End Try
        If lines.Count > 0 Then pages.Add(New PaperPage With {.FontSize = fontSize, .Lines = lines})
        PrintCourierPages(pages)
    End Sub

    ' VB6: Printer.Print Tab(iLM); line. One Courier job.
    Public Sub PrintTabbedLines(lines As IList(Of String), fontSize As Single, bold As Boolean)
        Dim page As New PaperPage With {.FontSize = fontSize, .Lines = New List(Of String)(lines)}
        PrintCourierPages(New List(Of PaperPage) From {page}, bold)
    End Sub

    Private Function Tabbed(text As String) As String
        If iLM <= 1 Then Return text
        Return Space(iLM - 1) & text
    End Function

    Private Sub SafeFileClose(n As Integer)
        Try
            FileClose(n)
        Catch
        End Try
    End Sub

    ' VB6: Printer.Print with Courier. Same A4 margins/pitch as ReportPageRenderer.
    Private Sub PrintCourierPages(pages As List(Of PaperPage), Optional bold As Boolean = True)
        If pages Is Nothing OrElse pages.Count = 0 Then Exit Sub
        Dim doc As New PrintDocument()
        doc.DefaultPageSettings.Landscape = False
        doc.DefaultPageSettings.Margins = New Margins(0, 0, 0, 0)
        Dim a4W = CInt(Math.Round(210.0R / 25.4R * 100.0R))
        Dim a4H = CInt(Math.Round(297.0R / 25.4R * 100.0R))
        Dim paperSize As PaperSize
        For Each paperSize In doc.PrinterSettings.PaperSizes
            If Math.Abs(paperSize.Width - a4W) < 15 AndAlso Math.Abs(paperSize.Height - a4H) < 15 Then
                doc.DefaultPageSettings.PaperSize = paperSize
                Exit For
            End If
        Next
        Dim pageIndex As Integer = 0
        Dim lineIndex As Integer = 0
        AddHandler doc.PrintPage,
            Sub(sender, e)
                Dim page = pages(pageIndex)
                Dim style = If(bold, FontStyle.Bold, FontStyle.Regular)
                Dim pointSize = page.FontSize
                If pointSize < 4.0F Then pointSize = PrintSettings.PaperPoint
                Dim pitchPt = PrintSettings.LinePitchPt(pointSize)
                e.Graphics.PageUnit = GraphicsUnit.Pixel
                Dim dpiX = e.Graphics.DpiX
                Dim dpiY = e.Graphics.DpiY
                If dpiX < 1 Then dpiX = 96
                If dpiY < 1 Then dpiY = dpiX
                Dim hardX = e.PageSettings.HardMarginX / 100.0F * dpiX
                Dim hardY = e.PageSettings.HardMarginY / 100.0F * dpiY
                Dim left = PrintSettings.MarginLeftPt / 72.0F * dpiX - hardX
                Dim top = PrintSettings.MarginTopPt / 72.0F * dpiY - hardY
                Dim bottomLimit = e.PageBounds.Height / 100.0F * dpiY - hardY - PrintSettings.MarginBottomPt / 72.0F * dpiY
                Dim lineHeight = pitchPt / 72.0F * dpiY
                Using f As New Font(PrintSettings.ReportFontName, pointSize, style, GraphicsUnit.Point)
                    Using format As New StringFormat(StringFormat.GenericTypographic)
                        format.FormatFlags = StringFormatFlags.MeasureTrailingSpaces Or StringFormatFlags.NoWrap
                        Dim y = top
                        Do While lineIndex < page.Lines.Count
                            If y + lineHeight > bottomLimit AndAlso lineIndex > 0 Then
                                e.HasMorePages = True
                                Exit Sub
                            End If
                            Dim text = page.Lines(lineIndex)
                            If text Is Nothing Then text = ""
                            text = text.Replace(ControlChars.Tab, Space(PrintSettings.TabWidthChars))
                            e.Graphics.DrawString(text, f, Brushes.Black, left, y, format)
                            y += lineHeight
                            lineIndex += 1
                        Loop
                    End Using
                End Using
                lineIndex = 0
                pageIndex += 1
                e.HasMorePages = pageIndex < pages.Count
            End Sub
        doc.Print()
    End Sub

    ' VB6: RAK. degrees.minutes to hh:mm:ss text.
    Public Function RAK(ByVal dX As Double) As String
        If dX = 0 Then
            RAK = " 0:00:00"
        Else
            sTxt = "00" & Trim(Str(dX))
            iLen = InStr(sTxt, ".")
            RAK = Mid(sTxt, iLen - 2, 2) & ":" & Mid(sTxt, iLen + 1, 2) & ":" & Mid(sTxt, iLen + 3, 2)
        End If
    End Function

    ' VB6: Format_RAK
    Public Function Format_RAK(ByVal dX As Double) As String
        If dX = 0 Then
            Format_RAK = " 0:00:00"
            Exit Function
        End If
        Dim sTxt = "00" & Trim(Str(dX))
        iPos = InStr(sTxt, ".")
        Format_RAK = Mid(sTxt, iPos - 2, 2) & ":" & Mid(sTxt, iPos + 1, 2) & ":" & Mid(sTxt, iPos + 3, 2)
    End Function

    ' VB6: Kla
    Public Function Kla(ByVal dX As Double) As String
        Dim iSign As Integer
        sSign = " "
        Txt = ""
        If dX = 0 Then
            Kla = "  0.00"
        Else
            iSign = Math.Sign(dX)
            If iSign = -1 Then sSign = "-"
            Txt = Trim(Str(Math.Round(Math.Abs(dX), 2)))
            Txt = "   " & Txt
            iLen = InStr(Txt, ".")
            If iLen = 0 Then
                Kla = sSign & LTrim(Txt) & "." & "00"
            Else
                If Mid(Txt, iLen + 2, 1) = "" Then Txt = Txt & "0"
                Kla = Mid(Txt, iLen - 3, 3) & "." & Mid(Txt, iLen + 1, 2)
                If Mid(Kla, 3, 1) = " " Then Kla = "  0" & Trim(Kla)
            End If
        End If
        Kla = Right("   " & Kla, 6) & sSign
    End Function

    ' VB6: Qr
    Public Function Qr(ByVal Txt As String, ByVal Times As Integer) As String
        If Right(Txt, 1) = "-" Then
            Qr = Right(Space(Times) & Trim(Txt), Times)
        Else
            Qr = Right(Space(Times) & Trim(Txt) & " ", Times)
        End If
    End Function

    ' VB6: Ql
    Public Function Ql(ByVal Txt As String, ByVal Times As Integer) As String
        Ql = Left(Txt & Space(Times), Times)
    End Function

    ' VB6: Replicate
    Public Function Replicate(ByVal sSym As String, ByVal iTimes As Integer) As String
        Replicate = ""
        For iX = 1 To iTimes
            Replicate = Replicate & sSym
        Next
        Replicate = Replicate & Chr(13)
    End Function

    ' VB6: Print_NewPage
    Public Sub Print_NewPage()
        ibkNewPage = ibkNewPage + 1
        tt("Page No. :" & Trim(CStr(ibkNewPage)))
        If ibkNewPage <> 30 Then
            tt(Chr(12))
        End If
    End Sub

    ' VB6: Print_Horoscope. Each file line is its own page. PageNum and Lines stay 0, so the trailing NewPage test does not run.
    Public Sub Print_Horoscope()
        Dim PageNum As Integer
        Dim Lines As Integer
        Dim LinesPerPage As Integer
        iLM = 5
        Dim pages As New List(Of PaperPage)
        Dim rowLines As New List(Of String)
        rowLines.Add("")
        rowLines.Add("")
        rowLines.Add("")
        SafeFileClose(1)
        FileOpen(1, ".\Text_Ganit.Txt", OpenMode.Input)
        Do While Not EOF(1)
            sTxt = LineInput(1)
            rowLines.Add(Space(iLM) & sTxt)
            pages.Add(New PaperPage With {.FontSize = 10, .Lines = rowLines})
            rowLines = New List(Of String)
        Loop
        pages.Add(New PaperPage With {.FontSize = 10, .Lines = rowLines})
        If PageNum > 1 And Lines < LinesPerPage Then
            pages.Add(New PaperPage With {.FontSize = 10, .Lines = New List(Of String)})
        End If
        PrintCourierPages(pages, False)
    End Sub

    ' VB6: Text_Printing_on_Paper_NotHoro
    Public Sub Text_Printing_on_Paper_NotHoro()
        Dim Lines As Integer
        Dim PageNum As Integer
        Dim LinesPerPage As Integer
        Lines = 6
        LinesPerPage = 60
        PageNum = 0
        Dim fontSize As Single = 10
        If sChoice = "NUMEROLOGY" Or sChoice = "PALMISTRY" Or sChoice = "GOCHAR" Or sChoice = "LALKITAB" Or
            sChoice = "GRAPHOLOGY" Or sChoice = "BIORHYTHMS" Or sChoice = "RESEARCH" Or sChoice = "MUHURAT" Then
            iTb = 0
        ElseIf sChoice = "MATCH_MAKING" Or sChoice = "VARSH" Then
            iTb = 15
            LinesPerPage = 80
            fontSize = 8
        Else
            iTb = 10
        End If

        Dim pages As New List(Of PaperPage)
        Dim pageLines As New List(Of String)
        Dim iBlank As Integer
        For iBlank = 1 To 6
            pageLines.Add("")
        Next
        SafeFileClose(1)
        FileOpen(1, ".\Text_Ganit.Txt", OpenMode.Input)
        Do While Not EOF(1)
            sTxt = LineInput(1)
            If sTxt = "..." Then
                EjectPaperPage(pages, pageLines, fontSize)
                Lines = 0
                PageNum = PageNum + 1
            End If
            pageLines.Add(TabAt(iTb, sTxt))
            Lines = Lines + 1
            If Lines = LinesPerPage Then
                EjectPaperPage(pages, pageLines, fontSize)
                PageNum = PageNum + 1
                For iBlank = 1 To 6
                    pageLines.Add("")
                Next
                Lines = 6
            End If
        Loop
        If PageNum > 1 And Lines < LinesPerPage Then EjectPaperPage(pages, pageLines, fontSize)
        ' Do not append an empty remainder after eject — that printed a blank final sheet.
        If pageLines.Count > 0 Then pages.Add(New PaperPage With {.FontSize = fontSize, .Lines = pageLines})
        PrintCourierPages(pages, False)
    End Sub

    ' VB6: PrintTxtCentered50
    Public Sub PrintTxtCentered50(ByVal Txt As String)
        tt(Space(50 - Len(Txt) / 2) & Txt)
    End Sub

    ' VB6: PrintTxtCentered50_VbDotNet
    Public Sub PrintTxtCentered50_VbDotNet(ByVal Txt As String)
        tt(Space(50 - CInt(Txt.Length) / 2) & Txt)
    End Sub

    ' VB6: PrintTopMargin6Rows
    Public Sub PrintTopMargin6Rows()
        For Z = 1 To 6
            tt("")
        Next
    End Sub

    ' VB6: Kala
    Public Function Kala(ByVal dX As Double) As String
        If dX = 0 Then
            Kala = "  0:00"
            Exit Function
        End If
        If InStr(CStr(dX), ".") = 0 Then
            Kala = CStr(dX)
            Exit Function
        End If
        sSign = Math.Sign(dX)
        If sSign = -1 Then sSign = "-" Else sSign = " "
        sTxt = "     " & Trim(Str(FNDM(Math.Abs(dX))))
        iPos = InStr(sTxt, ".")
        Kala = Mid(sTxt, iPos - 3, 3) & ":" & Mid(sTxt, iPos + 1, 2) & sSign
        If Mid(Kala, 3, 1) = " " Then Kala = "  0" & Trim(Kala)
    End Function

    ' VB6: fnGetTxtFromFile
    Public Function fnGetTxtFromFile(ByVal sDir As String, ByVal sFile As String) As String
        SafeFileClose(2)
        FileOpen(2, sDir & sFile, OpenMode.Input)
        fnGetTxtFromFile = InputString(2, LOF(2))
    End Function

    ' VB6: Print_Title_and_Line_of_9plts
    Public Sub Print_Title_and_Line_of_9plts(ByVal sTxt As String)
        Dim iSp1 As Integer
        iSp1 = 4
        tt("")
        tt(Space(50 - Len(sTxt) / 2) & sTxt)
        tt(Space(iLM) & StrDup(iLnl, "-"))
        tt(Space(iLM) & Ql("PLANETS->", 17) & "SUR" & Space(iSp1) & "CHA" & Space(iSp1) & "MAN" & Space(iSp1) & "BUD" & Space(iSp1) & "GUR" & Space(iSp1) & "SUK" & Space(iSp1) & "SAN" & Space(iSp1) & "RAH" & Space(iSp1) & "KET")
        tt(Space(iLM) & StrDup(iLnl, "-"))
    End Sub

    ' VB6: Print_Title_and_Line_of_7plts
    Public Sub Print_Title_and_Line_of_7plts(ByVal sTxt As String)
        Dim iSp1 As Integer
        iSp1 = 7
        tt("")
        tt(Space(50 - Len(sTxt) / 2) & sTxt)
        tt(Space(iLM) & StrDup(iLnl, "-"))
        tt(Space(iLM) & Ql("DESCRIPTION", 18) & "SUR" & Space(iSp1) & "CHA" & Space(iSp1) & "MAN" & Space(iSp1) & "BUD" & Space(iSp1) & "GUR" & Space(iSp1) & "SUK" & Space(iSp1) & "SAN" & Space(iSp1))
        tt(Space(iLM) & StrDup(iLnl, "-"))
    End Sub

    Private Sub EjectPaperPage(pages As List(Of PaperPage), ByRef pageLines As List(Of String), fontSize As Single)
        pages.Add(New PaperPage With {.FontSize = fontSize, .Lines = pageLines})
        pageLines = New List(Of String)
    End Sub

    Private Function TabAt(column As Integer, text As String) As String
        If column <= 1 Then Return text
        Return Space(column - 1) & text
    End Function
End Module
