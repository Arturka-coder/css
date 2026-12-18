using WebLabs.DAL.Interfaces;

namespace WebLabs.DAL;

public class DataManager
{
    public IDirectoriesRepository Directories { get; }
    public IMaterialsRepository Materials { get; }

    public DataManager(IDirectoriesRepository directories, IMaterialsRepository materials)
    {
        Directories = directories;
        Materials = materials;
    }
}
