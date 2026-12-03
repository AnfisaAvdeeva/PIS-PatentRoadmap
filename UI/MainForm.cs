using PatentRoadmap.Controllers;
using PatentRoadmap.Domain;
using PatentRoadmap.Repositories;
using PatentRoadmap.Services;

namespace PatentRoadmap.UI;

public class MainForm : Form
{
    private readonly QuestionnaireController _questionnaireController;
    private readonly RoadmapController _roadmapController;

    private readonly TextBox _name = new();
    private readonly ComboBox _citizenship = new();
    private readonly DateTimePicker _entryDate = new();
    private readonly CheckBox _vks = new();
    private readonly CheckBox _resettlement = new();
    private readonly Label _questionnaireStatus = new();
    private readonly FlowLayoutPanel _stepsPanel = new();

    public MainForm()
    {
        var repository = new UserRepository();
        var questionnaireService = new QuestionnaireService(repository);
        var rulesChecker = new RulesChecker();
        var roadmapService = new RoadmapService(repository, rulesChecker);

        _questionnaireController = new QuestionnaireController(questionnaireService);
        _roadmapController = new RoadmapController(roadmapService);

        Text = "Дорожная карта оформления патента";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(940, 780);
        MinimumSize = new Size(800, 680);
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(245, 247, 250);

        var tabs = new TabControl { Dock = DockStyle.Fill };
        var questionnaireTab = new TabPage("Анкета");
        var roadmapTab = new TabPage("Дорожная карта");
        tabs.TabPages.Add(questionnaireTab);
        tabs.TabPages.Add(roadmapTab);
        Controls.Add(tabs);

        BuildQuestionnaireTab(questionnaireTab);
        BuildRoadmapTab(roadmapTab);
    }

    private void BuildQuestionnaireTab(TabPage tab)
    {
        var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(28) };
        tab.Controls.Add(panel);

        panel.Controls.Add(new Label
        {
            Text = "Заполнение анкеты",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(28, 22)
        });

        AddLabel(panel, "ФИО иностранного гражданина", 30, 85);
        _name.SetBounds(30, 115, 440, 34);
        panel.Controls.Add(_name);

        AddLabel(panel, "Гражданство", 30, 170);
        _citizenship.SetBounds(30, 200, 440, 36);
        _citizenship.DropDownStyle = ComboBoxStyle.DropDownList;
        _citizenship.Items.AddRange(_questionnaireController.DisplayQuestionnaire().Cast<object>().ToArray());
        panel.Controls.Add(_citizenship);
        if (_citizenship.Items.Count > 0) _citizenship.SelectedIndex = 0;

        AddLabel(panel, "Дата въезда в Российскую Федерацию", 30, 255);
        _entryDate.SetBounds(30, 285, 440, 36);
        _entryDate.Format = DateTimePickerFormat.Short;
        _entryDate.MinDate = DateTime.Today.AddYears(-5);
        _entryDate.MaxDate = DateTime.Today.AddYears(5);
        _entryDate.Value = DateTime.Today;
        panel.Controls.Add(_entryDate);

        _vks.Text = "Я являюсь ВКС или членом семьи ВКС";
        _vks.SetBounds(30, 350, 760, 35);
        panel.Controls.Add(_vks);

        _resettlement.Text = "Я являюсь участником программы переселения или членом семьи участника";
        _resettlement.SetBounds(30, 395, 780, 42);
        panel.Controls.Add(_resettlement);

        var save = new Button
        {
            Text = "Сохранить анкету",
            Bounds = new Rectangle(30, 465, 200, 44),
            BackColor = Color.FromArgb(38, 91, 150),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        save.FlatAppearance.BorderSize = 0;
        save.Click += (_, _) => SaveQuestionnaire();
        panel.Controls.Add(save);

        _questionnaireStatus.SetBounds(30, 525, 790, 70);
        _questionnaireStatus.ForeColor = Color.FromArgb(45, 105, 70);
        panel.Controls.Add(_questionnaireStatus);
    }

    private static void AddLabel(Control parent, string text, int x, int y)
    {
        parent.Controls.Add(new Label
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        });
    }

    private void SaveQuestionnaire()
    {
        if (_citizenship.SelectedItem is not Citizenship citizenship)
        {
            _questionnaireStatus.ForeColor = Color.Firebrick;
            _questionnaireStatus.Text = "Выберите гражданство.";
            return;
        }

        bool saved = _questionnaireController.SubmitQuestionnaire(
            _name.Text,
            citizenship,
            _entryDate.Value,
            _vks.Checked,
            _resettlement.Checked);

        _questionnaireStatus.ForeColor = saved ? Color.DarkGreen : Color.Firebrick;
        _questionnaireStatus.Text = saved
            ? "Анкета успешно сохранена. Для формирования дорожной карты перейдите на соответствующую вкладку."
            : "Не удалось сохранить анкету. Проверьте ФИО, гражданство и дату въезда.";

        _stepsPanel.Controls.Clear();
    }

    private void BuildRoadmapTab(TabPage tab)
    {
        var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(25) };
        tab.Controls.Add(panel);

        panel.Controls.Add(new Label
        {
            Text = "Ваша дорожная карта",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(25, 20)
        });

        panel.Controls.Add(new Label
        {
            Text = "Выполните шаги дорожной карты в указанном порядке.",
            Location = new Point(28, 65),
            Size = new Size(820, 40),
            ForeColor = Color.DimGray
        });

        var create = new Button
        {
            Text = "Сформировать дорожную карту",
            Location = new Point(28, 115),
            Size = new Size(320, 42),
            BackColor = Color.FromArgb(38, 91, 150),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        create.FlatAppearance.BorderSize = 0;
        create.Click += (_, _) => CreateRoadmap();
        panel.Controls.Add(create);

        _stepsPanel.SetBounds(25, 175, 830, 500);
        _stepsPanel.AutoSize = true;
        _stepsPanel.FlowDirection = FlowDirection.TopDown;
        _stepsPanel.WrapContents = false;
        panel.Controls.Add(_stepsPanel);
    }

    private void CreateRoadmap()
    {
        _stepsPanel.Controls.Clear();
        Roadmap? roadmap = _roadmapController.OpenRoadmap();

        if (roadmap is null)
        {
            _stepsPanel.Controls.Add(new Label
            {
                Text = "Дорожную карту невозможно сформировать. Сначала сохраните корректную анкету и проверьте гражданство и выбранные статусы.",
                Size = new Size(790, 80),
                ForeColor = Color.Firebrick,
                Padding = new Padding(8)
            });
            return;
        }

        foreach (Step step in roadmap.Steps)
            _stepsPanel.Controls.Add(CreateStepCard(step));
    }

    private Control CreateStepCard(Step step)
    {
        bool isFirstStep = step.Name == "Внесение авансового платежа";
        int messageTop = isFirstStep ? 52 : 78;
        int messageWidth = 745;

        var card = new Panel
        {
            Width = 790,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 0, 12),
            Padding = new Padding(14),
            BorderStyle = BorderStyle.FixedSingle
        };

        var title = new Label
        {
            Text = step.Name,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            AutoSize = false,
            Size = new Size(messageWidth, 35),
            Location = new Point(14, 12)
        };

        card.Controls.Add(title);

        if (!isFirstStep)
        {
            var date = new Label
            {
                Text = $"Дата: {step.CalculatedDate:dd.MM.yyyy}",
                AutoSize = true,
                Location = new Point(14, 52),
                ForeColor = Color.FromArgb(38, 91, 150)
            };
            card.Controls.Add(date);
        }

        Size messageSize = TextRenderer.MeasureText(
            step.Message,
            Font,
            new Size(messageWidth, 0),
            TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);

        var message = new Label
        {
            Text = step.Message,
            AutoSize = false,
            Size = new Size(messageWidth, messageSize.Height + 6),
            Location = new Point(14, messageTop),
            Visible = true
        };

        card.Controls.Add(message);
        card.Height = messageTop + message.Height + 18;

        return card;
    }
}
