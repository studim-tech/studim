// Mock data for Parent Portal

export type DocumentStatus = 
  | 'Потрібно'
  | 'Завантажено'
  | 'Надіслано'
  | 'Отримано'
  | 'Прийнято'
  | 'Відхилено';

export type Phase = 'Вступ' | 'Зарахування' | 'Переїзд' | 'Навчання';

export interface ParentDocument {
  id: string;
  title: string;
  phase: Phase;
  status: DocumentStatus;
  lastAction?: string;
  curatorComment?: string;
  requirement: string;
  tooltip: string;
  deadline?: string;
  fileName?: string;
  uploadedDate?: string;
  rejectionReason?: string;
  allowedDateRange?: string;
}

export interface Visit {
  id: string;
  type: 'Поліція' | 'Медкомісія';
  date: string;
  time: string;
  city: string;
  address: string;
  status: 'Записаний' | 'Був' | 'Чекаємо картку' | 'Отримав' | 'Пройшов' | 'Не пройшов';
  pin?: string;
  checklist: string[];
}

export interface StudentInfo {
  fullName: string;
  dateOfBirth: string;
  university?: string;
  city?: string;
  currentStage: string;
}

export interface ParentInfo {
  fullName: string;
  phone: string;
  email: string;
  curatorName: string;
  curatorPhone: string;
  curatorEmail: string;
}

// Current student
export const currentStudent: StudentInfo = {
  fullName: 'Іваненко Олександр Петрович',
  dateOfBirth: '15.03.2006',
  university: 'Університет Коменського',
  city: 'Братислава',
  currentStage: 'Нострифікація'
};

// Current parent
export const currentParent: ParentInfo = {
  fullName: 'Іваненко Петро Миколайович',
  phone: '+380 67 123 4567',
  email: 'ivanov.petro@gmail.com',
  curatorName: 'Ковальчук Марія',
  curatorPhone: '+421 905 123 456',
  curatorEmail: 'maria.kovalchuk@studim.sk'
};

// Document checklist
export const parentDocuments: ParentDocument[] = [
  // Етап 1
  {
    id: 'doc-1',
    title: 'Паспорт студента (скан)',
    phase: 'Етап 1',
    status: 'Прийнято',
    requirement: 'PDF або JPG, всі сторінки з даними',
    tooltip: 'Завантажте скановану копію всіх сторінок паспорта студента, які містять дані (фото, ПІБ, дата народження, прописка)',
    fileName: 'passport_student.pdf',
    uploadedDate: '12.02.2025',
    lastAction: '12.02.2025 - Завантажено'
  },
  {
    id: 'doc-2',
    title: 'Паспорт батька/матері (скан)',
    phase: 'Етап 1',
    status: 'Прийнято',
    requirement: 'PDF або JPG, всі сторінки з даними (для студентів до 18 років)',
    tooltip: 'Якщо студенту менше 18 років, завантажте скан паспорта одного з батьків',
    fileName: 'passport_parent.pdf',
    uploadedDate: '12.02.2025',
    lastAction: '13.02.2025 - Перевірено куратором'
  },
  {
    id: 'doc-3',
    title: 'Životopis (словацькою, Word)',
    phase: 'Етап 1',
    status: 'Відхилено',
    requirement: 'Формат .doc або .docx, словацькою мовою',
    tooltip: 'Автобіографія студента словацькою мовою. Ми надамо вам шаблон для заповнення.',
    rejectionReason: 'Файл у форматі PDF. Потрібен Word документ (.doc або .docx)',
    lastAction: '14.02.2025 - Відхилено'
  },
  {
    id: 'doc-4',
    title: 'Табель-виписка оцінок (скан)',
    phase: 'Етап 1',
    status: 'Надіслано',
    requirement: 'PDF, оригінал потрібно надіслати поштою до 10-12 квітня',
    tooltip: 'Скан табеля або виписки оцінок. Оригінал документа має бути відправлений поштою до офісу.',
    deadline: '2025-04-10',
    fileName: 'grades.pdf',
    uploadedDate: '15.02.2025',
    lastAction: '15.02.2025 - Завантажено'
  },
  {
    id: 'doc-5',
    title: 'Довіреність (скан)',
    phase: 'Етап 1',
    status: 'Завантажено',
    requirement: 'PDF, з нотаріальним завіренням',
    tooltip: 'Довіреність на представництво інтересів студента. Має бути нотаріально завірена.',
    deadline: '2025-04-10',
    fileName: 'power_of_attorney.pdf',
    uploadedDate: '16.02.2025',
    lastAction: '16.02.2025 - Завантажено'
  },
  {
    id: 'doc-6',
    title: 'Апостиль на довіреність',
    phase: 'Етап 1',
    status: 'Отримано',
    requirement: 'PDF, окремий файл',
    tooltip: 'Апостиль на довіреність. Завантажується окремим файлом.',
    deadline: '2025-04-10',
    fileName: 'apostille.pdf',
    uploadedDate: '16.02.2025',
    lastAction: '17.02.2025 - Отримано куратором'
  },
  {
    id: 'doc-7',
    title: 'Фото 3×3.5 см (6 шт.)',
    phase: 'Етап 1',
    status: 'Потрібно',
    requirement: 'Цифровий файл JPG; оригінали надати особисто або поштою',
    tooltip: 'Фото студента розміром 3×3.5 см. Завантажте цифровий файл, а 6 роздрукованих фото надішліть або передайте куратору.',
    deadline: '2025-04-10'
  },
  // ДПА
  {
    id: 'doc-8',
    title: 'Атестат з оцінками ДПА',
    phase: 'ДПА',
    status: 'Потрібно',
    requirement: 'PDF, скан атестата з результатами ДПА',
    tooltip: 'Атестат про повну загальну середню освіту з оцінками ДПА. Бали неважливі, важлива сама наявність ДПА.',
    deadline: '2025-06-20'
  },
  // Нострифікація
  {
    id: 'doc-9',
    title: 'Анкета на нострифікацію',
    phase: 'Нострифікація',
    status: 'Потрібно',
    requirement: 'PDF, заповнена анкета (форма залежить від віку)',
    tooltip: 'Анкета для нострифікації атестата. Різні форми для повнолітніх і неповнолітніх студентів.',
    deadline: '2025-07-15'
  },
  {
    id: 'doc-10',
    title: 'Атестат (оригінал з апостилем)',
    phase: 'Нострифікація',
    status: 'Потрібно',
    requirement: 'PDF скан; оригінал має бути з підписом директора і апостилем МОН',
    tooltip: 'Атестат з апостилем Міністерства освіти України (Київ). Має бути підпис директора школи.',
    deadline: '2025-07-15'
  },
  {
    id: 'doc-11',
    title: 'Додаток до атестата (оригінал з апостилем)',
    phase: 'Нострифікація',
    status: 'Потрібно',
    requirement: 'PDF скан; оригінал має бути з підписом директора і апостилем МОН',
    tooltip: 'Додаток до атестата з апостилем. Має бути підпис директора школи та апостиль МОН.',
    deadline: '2025-07-15'
  },
  // Побут
  {
    id: 'doc-12',
    title: 'Довідка про несудимість (апостиль)',
    phase: 'Побут',
    status: 'Потрібно',
    requirement: 'Видана між 10.08–20.08; Повна; для іноземних установ',
    tooltip: 'Довідка про несудимість з апостилем. ВАЖЛИВО: має бути видана в період 10-20 серпня, повна форма, для іноземних установ.',
    deadline: '2025-08-25',
    allowedDateRange: '10.08–20.08'
  },
  {
    id: 'doc-13',
    title: 'Довідка з банку (2800 €)',
    phase: 'Побут',
    status: 'Потрібно',
    requirement: 'Українською мовою; від 15.08; еквівалент 2800€ прописом; мокра печатка',
    tooltip: 'Довідка з банку про наявність коштів. ВАЖЛИВО: тільки українською (не двомовна!), дата від 15 серпня, сума 2800€ має бути прописом, з мокрою печаткою банку.',
    deadline: '2025-08-25',
    allowedDateRange: 'від 15.08'
  },
  {
    id: 'doc-14',
    title: 'Анкета на побут',
    phase: 'Побут',
    status: 'Потрібно',
    requirement: 'PDF, заповнена анкета',
    tooltip: 'Анкета для оформлення тимчасового проживання (ВНЖ).',
    deadline: '2025-08-25'
  },
  {
    id: 'doc-15',
    title: 'Заява на ВНЖ (підписана)',
    phase: 'Побут',
    status: 'Потрібно',
    requirement: 'PDF скан підписаної заяви; форма залежить від віку',
    tooltip: 'Заява на тимчасове проживання. Підписується студентом (якщо повнолітній) або батьками (якщо неповнолітній).',
    deadline: '2025-08-25'
  }
];

// Visits
export const visits: Visit[] = [
  {
    id: 'visit-1',
    type: 'Поліція',
    date: '15.09.2025',
    time: '10:30',
    city: 'Братислава',
    address: 'Štefánikova 15, 811 05 Bratislava',
    status: 'Записаний',
    pin: '3847',
    checklist: [
      'Паспорт студента',
      'Підтвердження навчання',
      'Фото 3×3.5 см',
      'Документ про проживання',
      'Довідка про несудимість',
      'Страховий поліс'
    ]
  },
  {
    id: 'visit-2',
    type: 'Медкомісія',
    date: '22.09.2025',
    time: '14:00',
    city: 'Братислава',
    address: 'Ružinovská poliklinika, Ružinovská 10',
    status: 'Записаний',
    checklist: [
      'Паспорт студента',
      'Страховий поліс',
      'Гроші на оплату (приблизно 30€)'
    ]
  }
];

// Helper functions
export function getNextDeadline(): { text: string; date: string; daysLeft: number } | null {
  const now = new Date();
  const docsWithDeadlines = parentDocuments
    .filter(doc => doc.deadline && (doc.status === 'Потрібно' || doc.status === 'Відхилено'))
    .map(doc => ({
      text: `${doc.title} (${doc.phase})`,
      date: doc.deadline!,
      daysLeft: Math.ceil((new Date(doc.deadline!).getTime() - now.getTime()) / (1000 * 60 * 60 * 24))
    }))
    .sort((a, b) => a.daysLeft - b.daysLeft);

  return docsWithDeadlines.length > 0 ? docsWithDeadlines[0] : null;
}

export function getUpcomingDeadlines(limit: number = 4): { 
  id: string;
  title: string; 
  phase: string; 
  date: string; 
  daysLeft: number;
  isPastDue: boolean;
}[] {
  const now = new Date();
  const docsWithDeadlines = parentDocuments
    .filter(doc => doc.deadline && (doc.status === 'Потрібно' || doc.status === 'Відхилено'))
    .map(doc => ({
      id: doc.id,
      title: doc.title,
      phase: doc.phase,
      date: doc.deadline!,
      daysLeft: Math.ceil((new Date(doc.deadline!).getTime() - now.getTime()) / (1000 * 60 * 60 * 24)),
      isPastDue: new Date(doc.deadline!).getTime() < now.getTime()
    }))
    .sort((a, b) => a.daysLeft - b.daysLeft)
    .slice(0, limit);

  return docsWithDeadlines;
}

export function getOutstandingCount(): number {
  return parentDocuments.filter(doc => 
    doc.status === 'Потрібно' || doc.status === 'Відхилено'
  ).length;
}

export function getPhaseProgress(): { phase: string; status: 'completed' | 'current' | 'upcoming' }[] {
  const phases = ['Етап 1', 'ДПА', 'Нострифікація', 'Побут'];
  const currentPhaseIndex = phases.indexOf(currentStudent.currentStage);

  return phases.map((phase, index) => ({
    phase,
    status: index < currentPhaseIndex ? 'completed' : index === currentPhaseIndex ? 'current' : 'upcoming'
  }));
}