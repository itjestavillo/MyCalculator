Public Class Calculator
    Private _valueHolder As Double
    Private _operator As Char
    Private _isNewEntry As Boolean = True

    Public Property CurrentValue As Double
        Get
            Return _valueHolder
        End Get
        Set(value As Double)
            _valueHolder = value
        End Set
    End Property

    Public Property [Operator] As Char
        Get
            Return _operator
        End Get
        Set(value As Char)
            _operator = value
        End Set
    End Property

    Public Property IsNewEntry As Boolean
        Get
            Return _isNewEntry
        End Get
        Set(value As Boolean)
            _isNewEntry = value
        End Set
    End Property

    Public Function Calculate(secondValue As Double) As Double
        Select Case _operator
            Case "+"c
                _valueHolder += secondValue
            Case "-"c
                _valueHolder -= secondValue
            Case "*"c
                _valueHolder *= secondValue
            Case "/"c
                If secondValue <> 0 Then
                    _valueHolder /= secondValue
                Else
                    Throw New DivideByZeroException("Cannot divide by zero.")
                End If
        End Select

        Return _valueHolder
    End Function

    Public Sub Clear()
        _valueHolder = 0
        _operator = Nothing
        _isNewEntry = True
    End Sub
End Class

