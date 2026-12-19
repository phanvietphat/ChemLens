-- Repeatable seed data for roles, RBAC, bilingual lessons, visual entries, and quizzes.

BEGIN;

INSERT INTO roles (name, description_vi, description_en)
VALUES
    ('Guest', 'Khach tham', 'Guest visitor'),
    ('Student', 'Hoc sinh hoc va lam bai', 'Student learner'),
    ('Teacher', 'Giao vien soan bai va xem thong ke', 'Teacher author and analytics viewer'),
    ('Admin', 'Quan tri he thong va phan quyen', 'System administrator')
ON CONFLICT (name) DO UPDATE SET
    description_vi = EXCLUDED.description_vi,
    description_en = EXCLUDED.description_en;

INSERT INTO permissions (key, description_vi, description_en)
VALUES
    ('content.read_published', 'Doc noi dung da xuat ban', 'Read published content'),
    ('content.read_drafts', 'Doc bai nhap', 'Read draft content'),
    ('content.write', 'Tao va sua noi dung', 'Create and edit content'),
    ('content.publish', 'Xuat ban va go xuat ban', 'Publish and unpublish content'),
    ('content.delete', 'Xoa noi dung', 'Delete content'),
    ('quiz.take_practice', 'Lam bai luyen tap', 'Take practice quizzes'),
    ('quiz.take_official', 'Lam bai kiem tra', 'Take official assessments'),
    ('progress.read_own', 'Xem tien do ca nhan', 'Read own learning progress'),
    ('survey.submit', 'Gui khao sat', 'Submit surveys'),
    ('analytics.view_public', 'Xem thong ke cong khai', 'View public analytics'),
    ('analytics.view_skkn', 'Xem thong ke SKKN', 'View SKKN analytics'),
    ('analytics.export_csv', 'Xuat CSV', 'Export CSV'),
    ('users.provision_student', 'Tao tai khoan hoc sinh duoc phan quyen', 'Provision student accounts'),
    ('users.manage_staff', 'Quan ly tai khoan giao vien va quan tri vien', 'Manage staff accounts'),
    ('permissions.manage', 'Quan ly vai tro va quyen', 'Manage roles and permissions')
ON CONFLICT (key) DO UPDATE SET
    description_vi = EXCLUDED.description_vi,
    description_en = EXCLUDED.description_en;

INSERT INTO role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM roles r
JOIN permissions p ON
    (r.name = 'Student' AND p.key IN (
        'content.read_published', 'quiz.take_practice', 'quiz.take_official',
        'progress.read_own', 'survey.submit', 'analytics.view_public'
    ))
    OR (r.name = 'Teacher' AND p.key IN (
        'content.read_published', 'content.read_drafts', 'content.write', 'content.publish',
        'analytics.view_public', 'analytics.view_skkn', 'analytics.export_csv'
    ))
    OR (r.name = 'Admin')
ON CONFLICT (role_id, permission_id) DO NOTHING;

INSERT INTO entry_types (
    key, label_vi, label_en, icon, color, schema_template_json, is_active, is_published
)
VALUES
    ('element', 'Nguyen to', 'Element', 'atom', '#38bdf8', '{}'::jsonb, true, true),
    ('term', 'Thuat ngu', 'Term', 'book', '#8b5cf6', '{}'::jsonb, true, true),
    ('compound_or_substance', 'Hop chat / Chat', 'Compound or substance', 'flask', '#10b981', '{}'::jsonb, true, true),
    ('reaction_or_process', 'Phan ung / Qua trinh', 'Reaction or process', 'workflow', '#f59e0b', '{}'::jsonb, true, true),
    ('lab_tool_or_method', 'Dung cu / Phuong phap', 'Lab tool or method', 'microscope', '#ef4444', '{}'::jsonb, true, true),
    ('property_or_law', 'Tinh chat / Dinh luat', 'Property or law', 'scale', '#64748b', '{}'::jsonb, true, true)
ON CONFLICT (key) DO UPDATE SET
    label_vi = EXCLUDED.label_vi,
    label_en = EXCLUDED.label_en,
    icon = EXCLUDED.icon,
    color = EXCLUDED.color,
    schema_template_json = EXCLUDED.schema_template_json,
    is_active = EXCLUDED.is_active,
    is_published = EXCLUDED.is_published;

INSERT INTO users (
    role_id, username, email, password_hash, full_name, student_code, grade, is_active
)
SELECT r.id,
       v.username,
       v.email,
       v.password_hash,
       v.full_name,
       v.student_code,
       v.grade,
       true
FROM roles r
JOIN (VALUES
    ('Admin', 'admin', 'admin@chemlens.local', '$2b$12$irNdTnRkl/lmfAXH0SASDehKGDL2cJuebS4184EVdjPZwp8Y9JaSG', 'Quan tri vien ChemLens', NULL, NULL),
    ('Teacher', 'teacher', 'teacher@chemlens.local', '$2b$12$irNdTnRkl/lmfAXH0SASDehKGDL2cJuebS4184EVdjPZwp8Y9JaSG', 'Co Nguyen Thi Hoa', NULL, 11),
    ('Student', 'student', 'student@chemlens.local', '$2b$12$irNdTnRkl/lmfAXH0SASDehKGDL2cJuebS4184EVdjPZwp8Y9JaSG', 'Nguyen Van An', 'HS11001', 11)
) AS v(role_name, username, email, password_hash, full_name, student_code, grade)
ON r.name = v.role_name
ON CONFLICT (username) DO UPDATE SET
    email = EXCLUDED.email,
    full_name = EXCLUDED.full_name,
    student_code = EXCLUDED.student_code,
    grade = EXCLUDED.grade,
    is_active = true;

UPDATE users u
SET created_by_user_id = teacher.id
FROM users teacher
WHERE u.username = 'student'
  AND teacher.username = 'teacher';

INSERT INTO user_permissions (user_id, permission_id, granted_by_user_id)
SELECT teacher.id, p.id, admin.id
FROM users teacher
JOIN users admin ON admin.username = 'admin'
JOIN permissions p ON p.key = 'users.provision_student'
WHERE teacher.username = 'teacher'
ON CONFLICT (user_id, permission_id) DO NOTHING;

INSERT INTO topics (
    title_vi, title_en, slug, grade, summary_vi, summary_en, is_published
)
VALUES (
    'Anken',
    'Alkenes',
    'anken',
    11,
    'Cau tao, tinh chat hoa hoc va ung dung cua anken.',
    'Structure, chemical properties, and applications of alkenes.',
    true
)
ON CONFLICT (slug) DO UPDATE SET
    title_vi = EXCLUDED.title_vi,
    title_en = EXCLUDED.title_en,
    summary_vi = EXCLUDED.summary_vi,
    summary_en = EXCLUDED.summary_en,
    is_published = true;

INSERT INTO lessons (
    topic_id, author_user_id, title_vi, title_en, slug, grade,
    summary_vi, summary_en, analogy_json, steps_json, visual_scene_json, media_json,
    content_blocks_json, is_published
)
SELECT t.id, u.id,
       'Anken va lien ket doi C=C',
       'Alkenes and the C=C double bond',
       'anken-va-lien-ket-doi-c-c',
       11,
       'Bai hoc truc quan ve dang hinh, lien ket pi va phan ung cong cua anken.',
       'A visual lesson on geometry, pi bonding, and addition reactions of alkenes.',
       '{"analogyVi":"Lien ket doi C=C giong mot khu vuc di may bay: moi phan tu muon gia nhap thi can mo dap an lien ket pi.","analogyEn":"The C=C double bond is like an airport gate: an incoming molecule must interact with the accessible pi bond.","everydayTagVi":"Cong dien hinh","everydayTagEn":"Addition as joining a gate"}',
       '[{"step":1,"labelVi":"Quan sat lien ket","labelEn":"Observe the bond","contentVi":"Cac nguyen tu C lien ket boi lien ket sigma va lien ket pi.","contentEn":"The carbon atoms are joined by one sigma bond and one pi bond.","memoryTipVi":"Lien ket pi la vu khi linh hoat nhat."},{"step":2,"labelVi":"Tiep xen voi bromine","labelEn":"Meet bromine","contentVi":"Nucleophile pi dien electron thu hut Br2.","contentEn":"The electron-rich pi bond interacts with Br2.","memoryTipVi":"Nuoc bromine mat mau."},{"step":3,"labelVi":"Hinh thanh dibromoalkan","labelEn":"Form dibromoalkane","contentVi":"Hai nguyen tu brom tham gia vao hai carbon cua lien ket doi.","contentEn":"Two bromine atoms attach across the former double bond.","memoryTipVi":"C=C bien thanh C-C."}]',
       '{"sceneType":"before_after_reaction","moleculeFormula":"C2H4","highlightBond":"C=C","highlightColor":"#f59e0b","states":[{"id":"before","titleVi":"Ban dau","titleEn":"Before","descriptionVi":"Dap an bromine nau do","descriptionEn":"Brown-red bromine solution","solutionColor":"#b45309"},{"id":"after","titleVi":"Sau phan ung","titleEn":"After","descriptionVi":"Nhuoc thi khong mau","descriptionEn":"Colorless product mixture","solutionColor":"#fef3c7"}]}',
       '{"imageUrl":null,"imageAltVi":"Mo hinh lien ket doi C=C","imageAltEn":"C=C double bond model","videoEmbedUrl":null,"videoTitleVi":"Quan sat cong bromine","videoTitleEn":"Observe bromine addition","keyTimestamps":[{"seconds":45,"labelVi":"Hien tuong mat mau","labelEn":"Color fading"}]}',
       '[{"id":"heading-1","type":"heading","textVi":"Lien ket doi C=C","textEn":"The C=C double bond"},{"id":"paragraph-1","type":"paragraph","textVi":"Lien ket doi gom lien ket sigma va lien ket pi.","textEn":"The double bond contains one sigma bond and one pi bond."},{"id":"scene-1","type":"interactive_scene","scene":{"sceneType":"before_after_reaction","moleculeFormula":"C2H4","highlightBond":"C=C","highlightColor":"#f59e0b","states":[{"id":"before","titleVi":"Ban dau","titleEn":"Before","descriptionVi":"Dung dich bromine nau do","solutionColor":"#b45309"},{"id":"after","titleVi":"Sau phan ung","titleEn":"After","descriptionVi":"Dung dich mat mau","solutionColor":"#fef3c7"}]}},{"id":"game-1","type":"game_block","interactionType":"mcq","quizQuestionId":null}]'::jsonb,
       true
FROM topics t
JOIN users u ON u.username = 'teacher'
WHERE t.slug = 'anken'
ON CONFLICT (slug) DO UPDATE SET
    title_vi = EXCLUDED.title_vi,
    title_en = EXCLUDED.title_en,
    summary_vi = EXCLUDED.summary_vi,
    summary_en = EXCLUDED.summary_en,
    analogy_json = EXCLUDED.analogy_json,
    steps_json = EXCLUDED.steps_json,
    visual_scene_json = EXCLUDED.visual_scene_json,
    media_json = EXCLUDED.media_json,
    content_blocks_json = EXCLUDED.content_blocks_json,
    is_published = true;

INSERT INTO knowledge_entries (
    author_user_id, entry_type, title_vi, title_en, slug, summary_vi, summary_en,
    formula, image_url, video_embed_url, extra_data_json, is_published
)
SELECT u.id, 'element', 'Cacbon', 'Carbon', 'cacbon',
       'Nguyen to co 6 proton va la trung tam cua hoa hoc huu co.',
       'An element with 6 protons that is central to organic chemistry.',
       'C', NULL, NULL,
       '{"atomicNumber":6,"symbol":"C","safetyNoteVi":null,"colorToken":"#334155"}'::jsonb,
       true
FROM users u
WHERE u.username = 'teacher'
ON CONFLICT (slug) DO UPDATE SET
    title_vi = EXCLUDED.title_vi, title_en = EXCLUDED.title_en,
    summary_vi = EXCLUDED.summary_vi, summary_en = EXCLUDED.summary_en,
    formula = EXCLUDED.formula, extra_data_json = EXCLUDED.extra_data_json,
    is_published = true;

INSERT INTO knowledge_entries (
    author_user_id, entry_type, title_vi, title_en, slug, summary_vi, summary_en,
    formula, image_url, video_embed_url, extra_data_json, is_published
)
SELECT u.id, 'term', 'Lien ket pi', 'Pi bond', 'lien-ket-pi',
       'Lien ket nay hinh thanh tu su canh nhau cua cac orbital p.',
       'A bond formed by side-by-side overlap of p orbitals.',
       'pi', NULL, NULL,
       '{"bondType":"pi","colorToken":"#f59e0b"}'::jsonb,
       true
FROM users u
WHERE u.username = 'teacher'
ON CONFLICT (slug) DO UPDATE SET
    title_vi = EXCLUDED.title_vi, title_en = EXCLUDED.title_en,
    summary_vi = EXCLUDED.summary_vi, summary_en = EXCLUDED.summary_en,
    formula = EXCLUDED.formula, extra_data_json = EXCLUDED.extra_data_json,
    is_published = true;

INSERT INTO knowledge_entries (
    author_user_id, entry_type, title_vi, title_en, slug, summary_vi, summary_en,
    formula, image_url, video_embed_url, extra_data_json, is_published
)
SELECT u.id, 'compound_or_substance', 'Ethen', 'Ethene', 'ethen',
       'Anken don gian nhat voi mot lien ket doi carbon-carbon.',
       'The simplest alkene with one carbon-carbon double bond.',
       'C2H4', NULL, NULL,
       '{"molarMassGPerMol":28.05,"stateAtRoomTemperature":"gas","colorToken":"#60a5fa"}'::jsonb,
       true
FROM users u
WHERE u.username = 'teacher'
ON CONFLICT (slug) DO UPDATE SET
    title_vi = EXCLUDED.title_vi, title_en = EXCLUDED.title_en,
    summary_vi = EXCLUDED.summary_vi, summary_en = EXCLUDED.summary_en,
    formula = EXCLUDED.formula, extra_data_json = EXCLUDED.extra_data_json,
    is_published = true;

INSERT INTO knowledge_entries (
    author_user_id, entry_type, title_vi, title_en, slug, summary_vi, summary_en,
    formula, image_url, video_embed_url, extra_data_json, is_published
)
SELECT u.id, 'reaction_or_process', 'Phan ung cong bromine', 'Bromine addition',
       'phan-ung-cong-bromine',
       'Nuoc bromine tham gia vao lien ket doi va mat mau.',
       'Bromine adds across the double bond and loses its brown color.',
       'C2H4 + Br2 -> C2H4Br2', NULL, NULL,
       '{"equation":"C2H4 + Br2 -> C2H4Br2","observationVi":"Nhuoc thi bromine duoc mat mau","observationEn":"The bromine solution becomes colorless","colorToken":"#b45309"}'::jsonb,
       true
FROM users u
WHERE u.username = 'teacher'
ON CONFLICT (slug) DO UPDATE SET
    title_vi = EXCLUDED.title_vi, title_en = EXCLUDED.title_en,
    summary_vi = EXCLUDED.summary_vi, summary_en = EXCLUDED.summary_en,
    formula = EXCLUDED.formula, extra_data_json = EXCLUDED.extra_data_json,
    is_published = true;

INSERT INTO knowledge_entries (
    author_user_id, entry_type, title_vi, title_en, slug, summary_vi, summary_en,
    formula, image_url, video_embed_url, extra_data_json, is_published
)
SELECT u.id, 'lab_tool_or_method', 'Nuoc bromine', 'Bromine water', 'nuoc-bromine',
       'Dung dich mau nau do dung de nhan biet lien ket khong no.',
       'Brown-red solution used to test unsaturation.',
       'Br2(aq)', NULL, NULL,
       '{"hazard":"oxidizer","observationVi":"Dung dich mat mau khi co anken","observationEn":"The solution fades in the presence of an alkene","colorToken":"#d97706"}'::jsonb,
       true
FROM users u
WHERE u.username = 'teacher'
ON CONFLICT (slug) DO UPDATE SET
    title_vi = EXCLUDED.title_vi, title_en = EXCLUDED.title_en,
    summary_vi = EXCLUDED.summary_vi, summary_en = EXCLUDED.summary_en,
    formula = EXCLUDED.formula, extra_data_json = EXCLUDED.extra_data_json,
    is_published = true;

INSERT INTO knowledge_entries (
    author_user_id, entry_type, title_vi, title_en, slug, summary_vi, summary_en,
    formula, image_url, video_embed_url, extra_data_json, is_published
)
SELECT u.id, 'property_or_law', 'Quy tac Markovnikov', 'Markovnikov rule',
       'quy-tac-markovnikov',
       'Quy tac du doan huong cong cua HX vao anken khong doi xung.',
       'A rule predicting regioselectivity of HX addition to unsymmetrical alkenes.',
       'HX', NULL, NULL,
       '{"statementVi":"Hydrogen them vao carbon co nhieu hydrogen hon.","statementEn":"Hydrogen attaches to the carbon already bearing more hydrogens.","colorToken":"#8b5cf6"}'::jsonb,
       true
FROM users u
WHERE u.username = 'teacher'
ON CONFLICT (slug) DO UPDATE SET
    title_vi = EXCLUDED.title_vi, title_en = EXCLUDED.title_en,
    summary_vi = EXCLUDED.summary_vi, summary_en = EXCLUDED.summary_en,
    formula = EXCLUDED.formula, extra_data_json = EXCLUDED.extra_data_json,
    is_published = true;

INSERT INTO lesson_entries (lesson_id, knowledge_entry_id, display_order)
SELECT l.id, e.id, links.display_order
FROM lessons l
CROSS JOIN knowledge_entries e
CROSS JOIN (SELECT 1 AS display_order) AS links
WHERE l.slug = 'anken-va-lien-ket-doi-c-c'
  AND e.slug = 'cacbon'
ON CONFLICT (lesson_id, knowledge_entry_id) DO UPDATE SET
    display_order = EXCLUDED.display_order;

INSERT INTO lesson_entries (lesson_id, knowledge_entry_id, display_order)
SELECT l.id, e.id, 2
FROM lessons l
CROSS JOIN knowledge_entries e
WHERE l.slug = 'anken-va-lien-ket-doi-c-c' AND e.slug = 'lien-ket-pi'
ON CONFLICT (lesson_id, knowledge_entry_id) DO UPDATE SET display_order = EXCLUDED.display_order;

INSERT INTO lesson_entries (lesson_id, knowledge_entry_id, display_order)
SELECT l.id, e.id, 3
FROM lessons l
CROSS JOIN knowledge_entries e
WHERE l.slug = 'anken-va-lien-ket-doi-c-c' AND e.slug = 'ethen'
ON CONFLICT (lesson_id, knowledge_entry_id) DO UPDATE SET display_order = EXCLUDED.display_order;

INSERT INTO lesson_entries (lesson_id, knowledge_entry_id, display_order)
SELECT l.id, e.id, 4
FROM lessons l
CROSS JOIN knowledge_entries e
WHERE l.slug = 'anken-va-lien-ket-doi-c-c' AND e.slug = 'phan-ung-cong-bromine'
ON CONFLICT (lesson_id, knowledge_entry_id) DO UPDATE SET display_order = EXCLUDED.display_order;

INSERT INTO lesson_entries (lesson_id, knowledge_entry_id, display_order)
SELECT l.id, e.id, 5
FROM lessons l
CROSS JOIN knowledge_entries e
WHERE l.slug = 'anken-va-lien-ket-doi-c-c' AND e.slug = 'nuoc-bromine'
ON CONFLICT (lesson_id, knowledge_entry_id) DO UPDATE SET display_order = EXCLUDED.display_order;

INSERT INTO lesson_entries (lesson_id, knowledge_entry_id, display_order)
SELECT l.id, e.id, 6
FROM lessons l
CROSS JOIN knowledge_entries e
WHERE l.slug = 'anken-va-lien-ket-doi-c-c' AND e.slug = 'quy-tac-markovnikov'
ON CONFLICT (lesson_id, knowledge_entry_id) DO UPDATE SET display_order = EXCLUDED.display_order;

INSERT INTO quiz_questions (
    lesson_id, topic_id, author_user_id, prompt_vi, prompt_en, interaction_type, difficulty,
    interaction_config_json, correct_answer_json, hint_vi, hint_en, feedback_vi, feedback_en, points, is_published
)
SELECT l.id, t.id, u.id,
       'Lien ket doi C=C co bao nhieu lien ket pi?',
       'How many pi bonds are in a C=C double bond?',
       'mcq', 'foundation',
       '{"options":[{"key":"A","textVi":"0","textEn":"0"},{"key":"B","textVi":"1","textEn":"1"},{"key":"C","textVi":"2","textEn":"2"},{"key":"D","textVi":"3","textEn":"3"}]}'::jsonb,
       '{"correctKey":"B"}'::jsonb,
       'Lien ket doi gom mot lien ket sigma va mot lien ket pi.',
       'A double bond consists of one sigma bond and one pi bond.',
       'Dung: C=C co mot lien ket pi.',
       'Correct: C=C contains one pi bond.',
       1, true
FROM lessons l
JOIN topics t ON t.id = l.topic_id
JOIN users u ON u.username = 'teacher'
WHERE l.slug = 'anken-va-lien-ket-doi-c-c'
  AND NOT EXISTS (
      SELECT 1
      FROM quiz_questions q
      WHERE q.lesson_id = l.id
        AND q.prompt_en = 'How many pi bonds are in a C=C double bond?'
  );

INSERT INTO quiz_questions (
    lesson_id, topic_id, author_user_id, prompt_vi, prompt_en, interaction_type, difficulty,
    interaction_config_json, correct_answer_json, hint_vi, hint_en, feedback_vi, feedback_en, points, is_published
)
SELECT l.id, t.id, u.id,
       'Noi moi vat tu voi hien tuong tuong ung.',
       'Match each item with its observation.',
       'matching', 'foundation',
       '{"leftItems":[{"id":"L1","text":"Nuoc bromine"},{"id":"L2","text":"Ethen"}],"rightItems":[{"id":"R1","text":"Nau do"},{"id":"R2","text":"Co lien ket doi"}]}'::jsonb,
       '{"pairs":[{"leftId":"L1","rightId":"R1"},{"leftId":"L2","rightId":"R2"}]}'::jsonb,
       'Tim dac diem mau va dac diem lien ket.',
       'Look for color and bonding characteristics.',
       'Hai cap noi da dung.',
       'Both pairs are correct.',
       2, true
FROM lessons l
JOIN topics t ON t.id = l.topic_id
JOIN users u ON u.username = 'teacher'
WHERE l.slug = 'anken-va-lien-ket-doi-c-c'
  AND NOT EXISTS (
      SELECT 1 FROM quiz_questions q
      WHERE q.lesson_id = l.id
        AND q.prompt_en = 'Match each item with its observation.'
  );

INSERT INTO quiz_questions (
    lesson_id, topic_id, author_user_id, prompt_vi, prompt_en, interaction_type, difficulty,
    interaction_config_json, correct_answer_json, hint_vi, hint_en, feedback_vi, feedback_en, points, is_published
)
SELECT l.id, t.id, u.id,
       'Hoan thanh phuong trinh: C2H4 + Br2 -> ____',
       'Complete the equation: C2H4 + Br2 -> ____',
       'fill_blank', 'intermediate',
       '{"template":"C2H4 + Br2 -> ____","choices":["C2H4Br2","C2H6","CO2"]}'::jsonb,
       '{"correctValue":"C2H4Br2"}'::jsonb,
       'Hai nguyen tu brom duoc cong vao lien ket doi.',
       'Two bromine atoms add across the double bond.',
       'Dung: dibromooetan la san pham cua cong bromine.',
       'Correct: dibromoethane is the bromine addition product.',
       2, true
FROM lessons l
JOIN topics t ON t.id = l.topic_id
JOIN users u ON u.username = 'teacher'
WHERE l.slug = 'anken-va-lien-ket-doi-c-c'
  AND NOT EXISTS (
      SELECT 1 FROM quiz_questions q
      WHERE q.lesson_id = l.id
        AND q.prompt_en = 'Complete the equation: C2H4 + Br2 -> ____'
  );

INSERT INTO quiz_questions (
    lesson_id, topic_id, author_user_id, prompt_vi, prompt_en, interaction_type, difficulty,
    interaction_config_json, correct_answer_json, hint_vi, hint_en, feedback_vi, feedback_en, points, is_published
)
SELECT l.id, t.id, u.id,
       'Chon thu thach phan ung phat hien anken.',
       'Choose the reagent used to detect an alkene.',
       'mini_lab', 'intermediate',
       '{"reagents":[{"id":"br2","labelVi":"Nuoc bromine","resultColor":"#fef3c7","observationVi":"Mat mau nau do"},{"id":"agno3","labelVi":"Dung dich AgNO3","resultColor":"#d1d5db","observationVi":"Khong thay hien tuong anken dac trung"}]}'::jsonb,
       '{"targetReagentId":"br2"}'::jsonb,
       'Tim dung dich hay mat mau khi gap lien ket doi.',
       'Look for the reagent that decolorizes with a double bond.',
       'Nuoc bromine mat mau khi tiep xuc voi ethen.',
       'Bromine water decolorizes when it reacts with ethene.',
       3, true
FROM lessons l
JOIN topics t ON t.id = l.topic_id
JOIN users u ON u.username = 'teacher'
WHERE l.slug = 'anken-va-lien-ket-doi-c-c'
  AND NOT EXISTS (
      SELECT 1 FROM quiz_questions q
      WHERE q.lesson_id = l.id
        AND q.prompt_en = 'Choose the reagent used to detect an alkene.'
  );

INSERT INTO learning_modules (
    topic_id, title_vi, title_en, slug, summary_vi, summary_en, is_published
)
SELECT t.id, 'Lo trinh Anken truc quan',
       'Visual Alkenes Learning Module',
       'lo-trinh-anken-truc-quan',
       'Noi dung tu kien thuc nen den bai thuc hanh',
       'A path from foundational knowledge to practical exercises',
       true
FROM topics t
WHERE t.slug = 'anken'
ON CONFLICT (slug) DO UPDATE SET
    title_vi = EXCLUDED.title_vi,
    title_en = EXCLUDED.title_en,
    is_published = true;

INSERT INTO module_lessons (learning_module_id, lesson_id, display_order)
SELECT m.id, l.id, 1
FROM learning_modules m
JOIN lessons l ON l.slug = 'anken-va-lien-ket-doi-c-c'
WHERE m.slug = 'lo-trinh-anken-truc-quan'
ON CONFLICT (learning_module_id, lesson_id) DO UPDATE SET
    display_order = EXCLUDED.display_order;

INSERT INTO flashcards (
    lesson_id, knowledge_entry_id, front_vi, front_en, back_vi, back_en, media_json, is_published
)
SELECT l.id, e.id,
       'Lien ket doi C=C gom nhung lien ket nao?',
       'What bonds make up a C=C double bond?',
       'Mot lien ket sigma va mot lien ket pi.',
       'One sigma bond and one pi bond.',
       '{"imageUrl":null,"videoEmbedUrl":null}',
       true
FROM lessons l
JOIN knowledge_entries e ON e.slug = 'lien-ket-pi'
WHERE l.slug = 'anken-va-lien-ket-doi-c-c'
  AND NOT EXISTS (
      SELECT 1
      FROM flashcards f
      WHERE f.lesson_id = l.id
        AND f.knowledge_entry_id = e.id
  );

INSERT INTO study_groups (
    name, description_vi, description_en, owner_user_id, grade, is_active
)
SELECT 'Nhom Hoa lop 11A',
       'Nhom luyen tap anken va thuat ngu tieng Anh',
       'Alkenes and English terminology practice group',
       u.id,
       11,
       true
FROM users u
WHERE u.username = 'teacher'
ON CONFLICT DO NOTHING;

INSERT INTO study_group_members (study_group_id, user_id)
SELECT g.id, u.id
FROM study_groups g
JOIN users u ON u.username = 'student'
WHERE g.name = 'Nhom Hoa lop 11A'
ON CONFLICT (study_group_id, user_id) DO NOTHING;

INSERT INTO student_sessions (
    user_id, is_guest, language_code, grade
)
SELECT u.id, false, 'vi', 11
FROM users u
WHERE u.username = 'student'
  AND NOT EXISTS (
      SELECT 1
      FROM student_sessions s
      WHERE s.user_id = u.id
        AND s.ended_at IS NULL
  );

INSERT INTO game_template_presets (
    preset_key, name_vi, name_en, interaction_type, config_json, answer_json, is_published
)
VALUES
    ('mcq-basic', 'Trac nghiem mot lua chon', 'Multiple choice', 'mcq',
     '{"options":[{"key":"A","textVi":"Lua chon A","textEn":"Option A"},{"key":"B","textVi":"Lua chon B","textEn":"Option B"}]}',
     '{"correctKey":"A"}', true),
    ('matching-basic', 'Noi cac cap', 'Matching pairs', 'matching',
     '{"leftItems":[{"id":"L1","text":"Muc A"}],"rightItems":[{"id":"R1","text":"Muc 1"}]}',
     '{"pairs":[{"leftId":"L1","rightId":"R1"}]}', true),
    ('fill-blank-basic', 'Dien vao cho trong', 'Fill in the blank', 'fill_blank',
     '{"template":"C2H4 + Br2 -> ____","choices":["C2H4Br2","C2H6","CO2"]}',
     '{"correctValue":"C2H4Br2"}', true),
    ('mini-lab-basic', 'Phong thi nghiem nho', 'Mini lab', 'mini_lab',
     '{"reagents":[{"id":"br2","labelVi":"Nuoc bromine","resultColor":"#fef3c7","observationVi":"Mat mau nau do"}]}',
     '{"targetReagentId":"br2"}', true)
ON CONFLICT (preset_key) DO UPDATE SET
    name_vi = EXCLUDED.name_vi,
    name_en = EXCLUDED.name_en,
    interaction_type = EXCLUDED.interaction_type,
    config_json = EXCLUDED.config_json,
    answer_json = EXCLUDED.answer_json,
    is_published = EXCLUDED.is_published;

COMMIT;
