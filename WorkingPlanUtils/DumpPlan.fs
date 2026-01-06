module DumpPlan

open CommonUtils

open CurriculumParser
open FSharp.Json
open System.IO

type ElectivesBlockDto =
    { Semester: int
      Number: int
      Specialization: string }

type DisciplineImplementationDto =
    { Semester: int
      LaborIntensity: int
      Realization: string
      Trajectory: string
      MonitoringTypes: string
      WorkHours: string
      Competences: string list }

type DisciplineDto =
    { Code: string
      RussianName: string
      EnglishName: string
      Type: DisciplineType
      ElectivesBlock: ElectivesBlockDto list
      Implementations: DisciplineImplementationDto list }

let dumpPlanToJson (plan: string) =
    let curriculum = DocxCurriculum(planCodeToFileName plan)

    let serializableDisciplines =
        curriculum.Disciplines
        |> Seq.map (fun d ->
            let electivesBlocks =
                d.ElectivesBlocks
                |> Seq.map (fun eb ->
                    { Semester = eb.Semester
                      Number = eb.Number
                      Specialization =
                        if isNull eb.Specialization then
                            ""
                        else
                            eb.Specialization.Name })
                |> Seq.toList

            let implementations =
                d.Implementations
                |> Seq.map (fun i ->
                    { Semester = i.Semester
                      LaborIntensity = i.LaborIntensity
                      Realization = i.Realization
                      Trajectory = i.Trajectory
                      MonitoringTypes = i.MonitoringTypes
                      WorkHours = i.WorkHours
                      Competences = i.Competences |> Seq.map (fun c -> c.Code + " - " + c.Description) |> Seq.toList })
                |> Seq.toList

            { Code = d.Code
              RussianName = d.RussianName
              EnglishName = d.EnglishName
              Type = d.Type
              ElectivesBlock = electivesBlocks
              Implementations = implementations })
        |> Seq.toList

    let result = Json.serialize serializableDisciplines

    File.WriteAllText(planCodeToFileName plan + ".json", result)
