import { ProjectForPerson } from "./project-for-person-info";

export interface PersonInfo{
    id: number;
    personName: string;
    positionID: number;
    positionName: string;
    projects: ProjectForPerson[]
}