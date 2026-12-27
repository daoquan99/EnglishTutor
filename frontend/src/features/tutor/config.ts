import type { CefrLevel, ConversationModeOption } from '../../types/live';

export const CEFR_LEVELS: { level: CefrLevel; label: string; desc: string }[] = [
  { level: 'A1', label: 'A1 · Beginner', desc: 'Câu ngắn 5-8 từ, tốc độ chậm' },
  { level: 'A2', label: 'A2 · Elementary', desc: 'Giao tiếp hàng ngày cơ bản' },
  { level: 'B1', label: 'B1 · Intermediate', desc: 'Phản xạ tự nhiên, phrasal verbs' },
  { level: 'B2', label: 'B2 · Upper-Int', desc: 'Tranh luận mạch lạc, câu phức' },
  { level: 'C1', label: 'C1 · Advanced', desc: 'Tốc độ bản xứ, idioms nâng cao' },
  { level: 'C2', label: 'C2 · Mastery', desc: 'Sắc thái học thuật & chuyên sâu' },
];

export const SPEECH_SPEEDS: { value: number; label: string }[] = [
  { value: 0.75, label: '0.75x' },
  { value: 0.9, label: '0.9x' },
  { value: 1.0, label: '1.0x' },
  { value: 1.15, label: '1.15x' },
  { value: 1.25, label: '1.25x' },
];

export const CONVERSATION_MODES: ConversationModeOption[] = [
  // --- 12 INTERVIEW & COACHING MODES ---
  {
    id: 'practice_interview',
    group: 'interview',
    name: '1. Practice Mode',
    descVi: 'Phỏng vấn và sửa ngữ pháp, từ vựng sau mỗi câu trả lời.',
    suggestedTopics: ['Backend .NET Developer Interview', 'Fullstack React & .NET Interview', 'Self-Introduction & Strengths'],
  },
  {
    id: 'real_interview',
    group: 'interview',
    name: '2. Real Interview Mode',
    descVi: 'Phỏng vấn như thực tế, không ngắt lời, đánh giá cuối buổi.',
    suggestedTopics: ['Senior Software Engineer Mock Interview', 'Product Engineer Final Round', 'Remote Global Team Interview'],
  },
  {
    id: 'hr_interview',
    group: 'interview',
    name: '3. HR Interview Mode',
    descVi: 'Hỏi về bản thân, kinh nghiệm, mức lương, lý do nghỉ việc, mục tiêu nghề nghiệp.',
    suggestedTopics: ['Salary Negotiation & Career Goals', 'Why Are You Leaving Your Current Job?', 'Culture Fit & Work Style'],
  },
  {
    id: 'technical_interview',
    group: 'interview',
    name: '4. Technical Interview Mode',
    descVi: 'Hỏi chuyên sâu về C#, .NET, SQL Server, API, Architecture...',
    suggestedTopics: ['C# .NET 10, EF Core & SQL Server Indexing', 'SignalR, WebSockets & Async/Await Internals', 'Clean Architecture, SOLID & DI'],
  },
  {
    id: 'system_design',
    group: 'interview',
    name: '5. System Design Mode',
    descVi: 'Yêu cầu thiết kế hệ thống, thảo luận kiến trúc, scalability, database.',
    suggestedTopics: ['Design a Real-Time Chat & Voice Streaming System', 'High-Traffic E-Commerce Checkout & Caching', 'Distributed Rate Limiter & Notification Service'],
  },
  {
    id: 'behavioral_star',
    group: 'interview',
    name: '6. Behavioral Interview Mode (STAR)',
    descVi: 'Hỏi tình huống teamwork, conflict, leadership theo phương pháp STAR.',
    suggestedTopics: ['Resolving Disagreement with a Teammate', 'Handling a Critical Production Outage Under Pressure', 'Leading a Feature with Tight Deadlines'],
  },
  {
    id: 'stress_interview',
    group: 'interview',
    name: '7. Stress Interview Mode',
    descVi: 'Đặt câu hỏi khó, phản biện và gây áp lực như một buổi phỏng vấn căng thẳng.',
    suggestedTopics: ['Defending Your Architecture Under 10x Traffic', 'Why Should We Hire You Over More Experienced Candidates?', 'Handling Scope Creep & Missed Deadlines'],
  },
  {
    id: 'rapid_fire',
    group: 'interview',
    name: '8. Rapid Fire Mode',
    descVi: 'Hỏi liên tục những câu ngắn, yêu cầu trả lời nhanh trong 15–30 giây.',
    suggestedTopics: ['Quick Backend & Database Concepts', 'Rapid Workplace & Daily Q&A', 'Elevator Pitch & Quick Reflexes'],
  },
  {
    id: 'deep_dive',
    group: 'interview',
    name: '9. Deep Dive Mode',
    descVi: 'Đào sâu câu trả lời bằng các câu hỏi "Why?", "How?", "What if?".',
    suggestedTopics: ['Database Query Optimization & Locking', 'Microservices vs Modular Monolith Trade-offs', 'Authentication, JWT & Security Best Practices'],
  },
  {
    id: 'english_coach',
    group: 'interview',
    name: '10. English Coach Mode',
    descVi: 'Tập trung sửa ngữ pháp, từ vựng, độ trôi chảy và diễn đạt chuyên nghiệp.',
    suggestedTopics: ['Speaking Fluently About My Workday', 'Upgrading Basic Sentences to Business English', 'Using Natural Idioms & Collocations'],
  },
  {
    id: 'pronunciation_coach',
    group: 'interview',
    name: '11. Pronunciation Mode',
    descVi: 'Luyện phát âm, trọng âm, ngữ điệu và độ rõ ràng khi trả lời.',
    suggestedTopics: ['Ending Sounds (/s/, /z/, /t/, /d/) & Linking', 'Word Stress in Technical Vocabulary', 'Natural Intonation & Sentence Rhythm'],
  },
  {
    id: 'resume_deep_dive',
    group: 'interview',
    name: '12. Resume Deep Dive Mode',
    descVi: 'AI đóng vai nhà tuyển dụng, phỏng vấn dựa trên CV và các dự án bạn từng làm.',
    suggestedTopics: ['My Recent .NET & React Project Architecture', 'Most Challenging Bug & Performance Bottleneck I Solved', 'My Role, Tech Stack & Team Impact'],
  },

  // --- 7 COMMUNICATION & WORKPLACE MODES ---
  {
    id: 'daily_conversation',
    group: 'communication',
    name: '13. Daily Conversation',
    descVi: 'Trò chuyện tự nhiên về cuộc sống hằng ngày, sở thích, du lịch.',
    suggestedTopics: ['Travel, Food & Exploring New Places', 'Weekend Plans, Sports & Video Games', 'Morning Routine & Work-Life Balance'],
  },
  {
    id: 'daily_standup',
    group: 'communication',
    name: '14. Daily Standup (Scrum)',
    descVi: 'Giả lập họp Scrum hằng ngày: báo cáo hôm qua, hôm nay và các blocker.',
    suggestedTopics: ['Sprint 14 Backend API Progress & DB Blocker', 'Frontend UI Release & QA Bug Triage', 'Pre-Release Deployment Sync'],
  },
  {
    id: 'technical_discussion',
    group: 'communication',
    name: '15. Technical Discussion',
    descVi: 'Tranh luận về giải pháp kỹ thuật và code review với đồng nghiệp.',
    suggestedTopics: ['Choosing Between Redis Cache & In-Memory Cache', 'Refactoring Legacy SQL Stored Procedures', 'Code Review: Async Streaming & Memory Allocation'],
  },
  {
    id: 'problem_solving',
    group: 'communication',
    name: '16. Problem Solving',
    descVi: 'Cùng AI phân tích bug, sự cố hệ thống và tìm hướng giải quyết.',
    suggestedTopics: ['Investigating High CPU & Slow SQL Queries in Production', 'Fixing WebSocket Disconnection After 10 Minutes', 'Debugging Memory Leak in Background Worker'],
  },
  {
    id: 'client_meeting',
    group: 'communication',
    name: '17. Client Meeting',
    descVi: 'Trao đổi yêu cầu và giải thích vấn đề kỹ thuật với khách hàng.',
    suggestedTopics: ['Clarifying New Feature Requirements with US Client', 'Explaining Why a Technical Migration Takes 2 Weeks', 'Demoing New Product Release to Stakeholders'],
  },
  {
    id: 'debate_mode',
    group: 'communication',
    name: '18. Debate Mode',
    descVi: 'Tranh luận đa chiều để luyện phản xạ và lập luận tiếng Anh sắc bén.',
    suggestedTopics: ['Will AI Replace Software Engineers or Empower Them?', 'Remote Work vs Office Work for Engineering Teams', 'Speed of Delivery vs Code Quality in Startups'],
  },
  {
    id: 'roleplay_mode',
    group: 'communication',
    name: '19. Roleplay Mode',
    descVi: 'AI đóng vai khách hàng, quản lý, đồng nghiệp hoặc người lạ theo kịch bản.',
    suggestedTopics: ['1-on-1 Performance Review with Engineering Manager', 'Checking In at an International Hotel & Airport', 'Onboarding a New Foreign Teammate'],
  },
];

