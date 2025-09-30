using PortalQAPro.Models;
using PortalQAPro.Servies;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VMS.DV.PD.Scripting;
using VMS.DV.PD.Scripting.ViewModels;


namespace PortalQAPro.ViewModels
{
    public class MainViewModel : ViewModelBase
    {

        //private string _patientId;

        //public string PatientId
        //{
        //    get { return _patientId; }
        //    set
        //    {
        //        _patientId = value;
        //        //perform some action when the property is set.
        //        SetProperty(ref _patientId, value);//notifies the view of a change in the patient id.
        //    }
        //}
        //public RelayCommand LoadPatientCommand { get; private set; }
        //Observable collection inherently implements INotifyPropertyChanged.
        public ObservableCollection<PlanModel> Plans { get; private set; }
        private PlanModel _selectedPlan;

        public PlanModel SelectedPlan
        {
            get { return _selectedPlan; }
            set
            {
                _selectedPlan = value;
                SetProperty(ref _selectedPlan, value);
                //Run method to load sessions from selected plan.
                if (SelectedPlan != null)
                {
                    OnLoadSessions();
                }
            }
        }


        public ObservableCollection<SessionModel> Sessions { get; private set; }

        private SessionModel _selectedSession;
        public SessionModel SelectedSession
        {
            get { return _selectedSession; }
            set
            {
                _selectedSession = value;
                SetProperty(ref _selectedSession, value);
                //Run method to load details from selected session.
            }
        }
        private ScriptContext _pdContext;
        private Patient _patient;
        public RAQAViewModel RAQAViewModel{ get; set; }
        public RelayCommand SessionAnalysisCommand { get; set; }
        //Constructor for MainViewModel (add using VMS.DV.PD.Scripting)
        public MainViewModel(ScriptContext pdContext)
        {
            _pdContext = pdContext;
            //inialize collections
            Plans = new ObservableCollection<PlanModel>();
            Sessions = new ObservableCollection<SessionModel>();
            RAQAViewModel = new RAQAViewModel();
            //Initialize commands
            //LoadPatientCommand = new RelayCommand(OnLoadPatient);
            SessionAnalysisCommand = new RelayCommand(OnAnalyzeSession);
            OnLoadPatient(null);
        }

        private void OnAnalyzeSession(object obj)
        {
            if (SelectedSession != null)
            {
                var pdPlan = _patient.PDPlanSetups.FirstOrDefault(p => p.Id == SelectedPlan.PlanId &&
                p.PlanSetup.Course.Id == SelectedPlan.CourseId);
                var pdSession = pdPlan.Sessions.FirstOrDefault(s => s.Id == SelectedSession.SessionId);
                if (pdSession != null)
                {
                    bool result = RAQAViewModel.AnalyzeRAQA(pdSession);
                    if (result)
                    {
                        System.Windows.MessageBox.Show("All fields passed QA");
                    }
                    else
                    {
                        System.Windows.MessageBox.Show("One or more fields failed QA. Please check the results.");
                    }
                }
            }
        }

        private void OnLoadPatient(object obj)
        {
            //if (!String.IsNullOrEmpty(PatientId))
            //{
            //    _pdApp.ClosePatient();//close any open patient before opening the next
            //    _patient = _pdApp.OpenPatientById(PatientId);
            //}
            _patient = _pdContext.Patient;
            if (_patient == null)
            {
                System.Windows.MessageBox.Show("Patient not found. please check patient id");
            }
            else
            {
                Plans.Clear();
                Sessions.Clear();
                foreach (var plan in _patient.PDPlanSetups)
                {
                    Plans.Add(new PlanModel
                    {
                        PlanId = plan.Id,
                        CourseId = plan.PlanSetup.Course.Id
                    });
                   
                }
            }
        }
        private void OnLoadSessions()
        {
            Sessions.Clear();
            var pdPlan = _patient.PDPlanSetups.FirstOrDefault(p => p.Id == SelectedPlan.PlanId &&
            p.PlanSetup.Course.Id == SelectedPlan.CourseId);
            foreach(var session in pdPlan.Sessions)
            {
                Sessions.Add(new SessionModel
                {
                    SessionId = session.Id,
                    SessionDate = session.SessionDate.ToString()
                });
            }
        }

    }
}
