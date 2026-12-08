Option Strict On

Imports System.Collections
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Text

Namespace Core

    ''' <summary>
    ''' JSON خفيف بلا أي اعتماد خارجي (يعمل على .NET Framework 4.8 وما بعده).
    ''' القيم: Dictionary(Of String, Object) للكائن، List(Of Object) للمصفوفة، String، Boolean، Long، Double، Nothing.
    ''' </summary>
    Public Module Json

        Public Function Parse(text As String) As Object
            Dim p As New JsonParser(text)
            Dim v As Object = p.ReadValue()
            p.SkipWhitespace()
            If Not p.AtEnd Then Throw New FormatException("JSON: unexpected characters after the value")
            Return v
        End Function

        Public Function Stringify(value As Object, Optional indented As Boolean = False) As String
            Dim sb As New StringBuilder()
            Write(sb, value, indented, 0)
            Return sb.ToString()
        End Function

        ' ---------- مساعدات القراءة الآمنة ----------

        Public Function Obj(value As Object) As Dictionary(Of String, Object)
            Dim d As Dictionary(Of String, Object) = TryCast(value, Dictionary(Of String, Object))
            If d Is Nothing Then Return New Dictionary(Of String, Object)()
            Return d
        End Function

        Public Function Arr(value As Object) As List(Of Object)
            Dim l As List(Of Object) = TryCast(value, List(Of Object))
            If l Is Nothing Then Return New List(Of Object)()
            Return l
        End Function

        ''' <summary>نص من الكائن، أو "" إن لم يوجد.</summary>
        Public Function S(d As Dictionary(Of String, Object), key As String) As String
            Dim v As Object = Nothing
            If d IsNot Nothing AndAlso d.TryGetValue(key, v) AndAlso v IsNot Nothing Then
                Return Convert.ToString(v, CultureInfo.InvariantCulture)
            End If
            Return ""
        End Function

        ' ---------- الكتابة ----------

        Private Sub Write(sb As StringBuilder, value As Object, indented As Boolean, level As Integer)
            If value Is Nothing Then
                sb.Append("null")
            ElseIf TypeOf value Is String Then
                WriteString(sb, CStr(value))
            ElseIf TypeOf value Is Boolean Then
                sb.Append(If(CBool(value), "true", "false"))
            ElseIf TypeOf value Is Dictionary(Of String, Object) Then
                WriteObject(sb, CType(value, Dictionary(Of String, Object)), indented, level)
            ElseIf TypeOf value Is IEnumerable Then
                WriteArray(sb, CType(value, IEnumerable), indented, level)
            ElseIf TypeOf value Is IFormattable Then
                sb.Append(CType(value, IFormattable).ToString(Nothing, CultureInfo.InvariantCulture))
            Else
                WriteString(sb, value.ToString())
            End If
        End Sub

        Private Sub NewLine(sb As StringBuilder, indented As Boolean, level As Integer)
            If Not indented Then Return
            sb.Append(vbLf)
            sb.Append(" "c, level * 2)
        End Sub

        Private Sub WriteObject(sb As StringBuilder, d As Dictionary(Of String, Object), indented As Boolean, level As Integer)
            sb.Append("{"c)
            Dim first As Boolean = True
            For Each kv As KeyValuePair(Of String, Object) In d
                If Not first Then sb.Append(","c)
                first = False
                NewLine(sb, indented, level + 1)
                WriteString(sb, kv.Key)
                sb.Append(If(indented, ": ", ":"))
                Write(sb, kv.Value, indented, level + 1)
            Next
            If Not first Then NewLine(sb, indented, level)
            sb.Append("}"c)
        End Sub

        Private Sub WriteArray(sb As StringBuilder, items As IEnumerable, indented As Boolean, level As Integer)
            sb.Append("["c)
            Dim first As Boolean = True
            For Each item As Object In items
                If Not first Then sb.Append(","c)
                first = False
                NewLine(sb, indented, level + 1)
                Write(sb, item, indented, level + 1)
            Next
            If Not first Then NewLine(sb, indented, level)
            sb.Append("]"c)
        End Sub

        Private Sub WriteString(sb As StringBuilder, s As String)
            sb.Append(""""c)
            For Each ch As Char In s
                Select Case ch
                    Case """"c : sb.Append("\""")
                    Case "\"c : sb.Append("\\")
                    Case ControlChars.Lf : sb.Append("\n")
                    Case ControlChars.Cr : sb.Append("\r")
                    Case ControlChars.Tab : sb.Append("\t")
                    Case Else
                        If AscW(ch) < 32 Then
                            sb.Append("\u").Append(AscW(ch).ToString("x4", CultureInfo.InvariantCulture))
                        Else
                            sb.Append(ch)
                        End If
                End Select
            Next
            sb.Append(""""c)
        End Sub

        ' ---------- المحلل ----------

        Private Class JsonParser
            Private ReadOnly _s As String
            Private _i As Integer

            Public Sub New(text As String)
                _s = If(text, "")
                _i = 0
            End Sub

            Public ReadOnly Property AtEnd As Boolean
                Get
                    Return _i >= _s.Length
                End Get
            End Property

            Public Sub SkipWhitespace()
                While _i < _s.Length AndAlso Char.IsWhiteSpace(_s(_i))
                    _i += 1
                End While
            End Sub

            Private Function Fail(msg As String) As Exception
                Return New FormatException("JSON: " & msg & " at position " & _i.ToString())
            End Function

            Public Function ReadValue() As Object
                SkipWhitespace()
                If AtEnd Then Throw Fail("unexpected end")
                Dim c As Char = _s(_i)
                Select Case c
                    Case "{"c : Return ReadObject()
                    Case "["c : Return ReadArray()
                    Case """"c : Return ReadString()
                    Case "t"c : Expect("true") : Return True
                    Case "f"c : Expect("false") : Return False
                    Case "n"c : Expect("null") : Return Nothing
                    Case Else : Return ReadNumber()
                End Select
            End Function

            Private Sub Expect(word As String)
                If String.CompareOrdinal(_s, _i, word, 0, word.Length) <> 0 Then Throw Fail("expected " & word)
                _i += word.Length
            End Sub

            Private Function ReadObject() As Dictionary(Of String, Object)
                Dim d As New Dictionary(Of String, Object)()
                _i += 1
                SkipWhitespace()
                If Not AtEnd AndAlso _s(_i) = "}"c Then
                    _i += 1
                    Return d
                End If
                Do
                    SkipWhitespace()
                    If AtEnd OrElse _s(_i) <> """"c Then Throw Fail("expected a property name")
                    Dim key As String = ReadString()
                    SkipWhitespace()
                    If AtEnd OrElse _s(_i) <> ":"c Then Throw Fail("expected ':'")
                    _i += 1
                    d(key) = ReadValue()
                    SkipWhitespace()
                    If AtEnd Then Throw Fail("unterminated object")
                    If _s(_i) = ","c Then
                        _i += 1
                    ElseIf _s(_i) = "}"c Then
                        _i += 1
                        Return d
                    Else
                        Throw Fail("expected ',' or '}'")
                    End If
                Loop
            End Function

            Private Function ReadArray() As List(Of Object)
                Dim l As New List(Of Object)()
                _i += 1
                SkipWhitespace()
                If Not AtEnd AndAlso _s(_i) = "]"c Then
                    _i += 1
                    Return l
                End If
                Do
                    l.Add(ReadValue())
                    SkipWhitespace()
                    If AtEnd Then Throw Fail("unterminated array")
                    If _s(_i) = ","c Then
                        _i += 1
                    ElseIf _s(_i) = "]"c Then
                        _i += 1
                        Return l
                    Else
                        Throw Fail("expected ',' or ']'")
                    End If
                Loop
            End Function

            Private Function ReadString() As String
                _i += 1
                Dim sb As New StringBuilder()
                While True
                    If AtEnd Then Throw Fail("unterminated string")
                    Dim c As Char = _s(_i)
                    _i += 1
                    If c = """"c Then Exit While
                    If c = "\"c Then
                        If AtEnd Then Throw Fail("bad escape")
                        Dim e As Char = _s(_i)
                        _i += 1
                        Select Case e
                            Case """"c : sb.Append(""""c)
                            Case "\"c : sb.Append("\"c)
                            Case "/"c : sb.Append("/"c)
                            Case "b"c : sb.Append(ControlChars.Back)
                            Case "f"c : sb.Append(ControlChars.FormFeed)
                            Case "n"c : sb.Append(ControlChars.Lf)
                            Case "r"c : sb.Append(ControlChars.Cr)
                            Case "t"c : sb.Append(ControlChars.Tab)
                            Case "u"c
                                If _i + 4 > _s.Length Then Throw Fail("bad \u escape")
                                sb.Append(ChrW(Integer.Parse(_s.Substring(_i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture)))
                                _i += 4
                            Case Else : Throw Fail("bad escape")
                        End Select
                    Else
                        sb.Append(c)
                    End If
                End While
                Return sb.ToString()
            End Function

            Private Function ReadNumber() As Object
                Dim start As Integer = _i
                While _i < _s.Length AndAlso ("+-0123456789.eE".IndexOf(_s(_i)) >= 0)
                    _i += 1
                End While
                If _i = start Then Throw Fail("unexpected character '" & _s(_i) & "'")
                Dim t As String = _s.Substring(start, _i - start)
                If t.IndexOfAny({"."c, "e"c, "E"c}) >= 0 Then
                    Return Double.Parse(t, NumberStyles.Float, CultureInfo.InvariantCulture)
                End If
                Return Long.Parse(t, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture)
            End Function
        End Class
    End Module
End Namespace
