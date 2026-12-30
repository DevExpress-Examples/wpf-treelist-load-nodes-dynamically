Imports System
Imports System.IO
Imports System.Linq

Namespace DynamicNodeLoading

    Public Class FileSystemItem

        Public Sub New(ByVal name As String, ByVal type As String, ByVal size As String, ByVal fullName As String)
            Me.Name = name
            ItemType = type
            Me.Size = size
            Me.FullName = fullName
        End Sub

        Public Property Name As String

        Public Property ItemType As String

        Public Property Size As String

        Public Property FullName As String
    End Class

    Public MustInherit Class FileSystemDataProvider

        Public MustOverride Function GetLogicalDrives() As String()

        Public MustOverride Function GetDirectories(ByVal path As String) As String()

        Public MustOverride Function GetFiles(ByVal path As String) As String()

        Public MustOverride Function HasItems(ByVal path As String) As Boolean

        Public MustOverride Function GetDirectoryName(ByVal path As String) As String

        Public MustOverride Function GetFileName(ByVal path As String) As String

        Public MustOverride Function GetFileSize(ByVal path As String) As String

        Friend Function GetFileSize(ByVal size As Long) As String
            If size >= 1024 Then Return String.Format("{0:### ### ###} KB", size / 1024)
            Return String.Format("{0} Bytes", size)
        End Function
    End Class

    Public Class FileSystemHelper
        Inherits FileSystemDataProvider

        Public Overrides Function GetLogicalDrives() As String()
            Return Directory.GetLogicalDrives()
        End Function

        Public Overrides Function GetDirectories(ByVal path As String) As String()
            Try
                Return Directory.EnumerateDirectories(path).ToArray()
            Catch __unusedUnauthorizedAccessException1__ As UnauthorizedAccessException
                Return New String() {}
            Catch __unusedIOException2__ As IOException
                Return New String() {}
            End Try
        End Function

        Public Overrides Function GetFiles(ByVal path As String) As String()
            Try
                Return Directory.EnumerateFiles(path).ToArray()
            Catch __unusedUnauthorizedAccessException1__ As UnauthorizedAccessException
                Return New String() {}
            Catch __unusedIOException2__ As IOException
                Return New String() {}
            End Try
        End Function

        Public Overrides Function HasItems(ByVal path As String) As Boolean
            Try
                Return Directory.EnumerateFileSystemEntries(path).Any()
            Catch __unusedUnauthorizedAccessException1__ As UnauthorizedAccessException
                Return False
            Catch __unusedIOException2__ As IOException
                Return False
            End Try
        End Function

        Public Overrides Function GetDirectoryName(ByVal path As String) As String
            Return New DirectoryInfo(path).Name
        End Function

        Public Overrides Function GetFileName(ByVal path As String) As String
            Return New FileInfo(path).Name
        End Function

        Public Overrides Function GetFileSize(ByVal path As String) As String
            Try
                Dim size As Long = New FileInfo(path).Length
                Return GetFileSize(size)
            Catch __unusedIOException1__ As IOException
                Return String.Empty
            End Try
        End Function
    End Class
End Namespace
