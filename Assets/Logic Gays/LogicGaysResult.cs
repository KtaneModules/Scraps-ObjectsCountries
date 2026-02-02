class LogicGaysResult {
    public LogicGaysComponent Component { get; set; }
    public string ChosenLocation { get; set; }
    public LogicGaysComponent Parent { get; set; }

    public LogicGaysResult(LogicGaysComponent component, string chosenLocation, LogicGaysComponent parent) {
        this.Component = component;
        this.ChosenLocation = chosenLocation;
        this.Parent = parent;
    }

    public static bool operator==(LogicGaysResult first, LogicGaysResult second) {
        return (first.Component == second.Component) && (first.ChosenLocation == second.ChosenLocation) && (first.Parent == second.Parent);
    }

    public static bool operator!=(LogicGaysResult first, LogicGaysResult second) {
        return (first.Component != second.Component) || (first.ChosenLocation != second.ChosenLocation) || (first.Parent != second.Parent);
    }
}
