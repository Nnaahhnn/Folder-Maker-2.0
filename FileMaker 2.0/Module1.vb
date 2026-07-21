'TODO:1. Change Procedure name to your own procedure name
'TODO:2.  Add Json package to the resources
'TODO:3. Create A Project Class
'TODO:4.  Create A Json file for the Project Class
'TODO:5.  Refactor writeFile procedure to take a string for data input
'TODO:6.  move the input variable up to the global class variable access
'TODO:7.  Seralize Project Class
'TODO:8.  Deseralize The Project json Class
'TODO:9.  Use snippets (insert comment) to add comments to procedures and functions
'TODO:10.Refactor your code to create subfolders in a separate procedure
'TODO:11.Remove reference comments

Imports Newtonsoft.Json

Module Module1

    'READ: 'More information on file reading and writing in the coursebook: pg 68: FileRead
    'https://drive.google.com/file/d/1qwb9Sq3bf9sWPdAUeiFX_xM1Knb4Ikpp/view


    Dim ProjectName As String
    Dim FullDirectory As String
    Sub Main()
        SerializeExplorer()
        'Text in following prompts can be changed for more immersive experience'
        Dim input As String = 0
        While input <> "exit"
            Console.WriteLine("Welcome To Routers Guild System")
            Console.WriteLine("///////////////////////////////")
            Console.WriteLine("please enter Expedition name")
            ProjectName = Console.ReadLine
            Console.WriteLine("Please enter a command  Exit | create")

            input = Console.ReadLine.ToString()
            If input = "create" Then
                MakeP2PProjectFolders()
            End If
        End While

    End Sub

    Private Sub MakeP2PProjectFolders()
        'TODO: Add Json database
        'TODO: Change MakeP2PProjectFolders to MakeProjectFolders


        Dim newFolderPath As String = My.Computer.FileSystem.SpecialDirectories.Desktop
        If ProjectName = "" Then
            ProjectName = " Not Set\"
        End If

        '  My.Computer.FileSystem.CreateDirectory(newFolderPath + ProjectName)
        CreateProjectFolder(newFolderPath, ProjectName)
        newFolderPath += "\" + ProjectName
        FullDirectory = newFolderPath

        'INSERT new folders by copy and pasting "CreateProjectFolder($"{newFolderPath}\" followed by new main folder name'

        CreateProjectFolder(newFolderPath, "\Expedition")
        CreateProjectFolder($"{newFolderPath}\Expedition", "Images")
        CreateProjectFolder($"{newFolderPath}\Expedition", "Journal Entries")
        CreateProjectFolder($"{newFolderPath}\Expedition", "Locations")

        WriteFile("ReadMe", newFolderPath)




        Console.WriteLine("Project created in: " + FullDirectory)
    End Sub





    Private Sub WriteFile(fileName As String, location As String)

        'Ref:https://docs.microsoft.com/en-us/dotnet/visual-basic/developing-apps/programming/drives-directories-files/how-to-write-text-to-files-with-a-streamwriter

        If fileName <> "" Then

            Dim file As System.IO.StreamWriter

            file = My.Computer.FileSystem.OpenTextFileWriter(location + "\" + fileName + ".txt", True)
            'Change the bottom text in ("") for updated ReadMe files'
            file.WriteLine("Good Luck on your expedition. Remain steady on our path to connecting this world and uncovering its secrets.")

            file.Close()

        End If

    End Sub

    Sub CreateProjectFolder(newFolderPath As String, ProjectName As String)

        My.Computer.FileSystem.CreateDirectory(newFolderPath + "\" + ProjectName)

    End Sub

    Sub SerializeExplorer()
        Dim myExplorer As New Explorer
        myExplorer.Name = "Hernan"
        myExplorer.Rank = "Acolyte"

        Dim Json As String = JsonConvert.SerializeObject(myExplorer)

        Dim Location As String = My.Computer.FileSystem.SpecialDirectories.Desktop



        Dim file As IO.StreamWriter
        file = My.Computer.FileSystem.OpenTextFileWriter(Location + "\ExplorerInfo.Json", True)
        file.WriteLine(Json)
        file.Close()

    End Sub

End Module