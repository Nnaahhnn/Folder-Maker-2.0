Imports Newtonsoft.Json


Module Module1

    Sub Main()
        SerializePlayer()
    End Sub

    Sub SerializePlayer()
        Dim myPlayer As New Player()
        myPlayer.Name = "Hernan"
        myPlayer.Age = "32"

        Dim Json As String = JsonConvert.SerializeObject(myPlayer)

        Dim Location As String = My.Computer.FileSystem.SpecialDirectories.Desktop



        Dim file As IO.StreamWriter
        file = My.Computer.FileSystem.OpenTextFileWriter(Location + "\jsonData.Json", True)
        file.WriteLine(Json)
        file.Close()
    End Sub

End Module
