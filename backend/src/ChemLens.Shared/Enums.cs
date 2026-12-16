namespace ChemLens.Shared;

public enum EntryType
{
    Element,
    Term,
    CompoundOrSubstance,
    ReactionOrProcess,
    LabToolOrMethod,
    PropertyOrLaw
}

public enum AssessmentStage
{
    Practice,
    PreTest,
    PostTest
}

public enum DifficultyLevel
{
    Foundation,
    Intermediate,
    Advanced
}

public enum InteractionType
{
    Mcq,
    Matching,
    FillBlank,
    MiniLab,
    OpenLesson,
    InspectEntry,
    PlayStepByStep,
    ViewHint,
    WatchVideoSegment,
    CompleteMatching,
    RunMiniLab
}

public enum LanguageCode
{
    Vi,
    En
}
